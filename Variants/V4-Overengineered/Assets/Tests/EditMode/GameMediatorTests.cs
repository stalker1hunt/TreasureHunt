using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using NUnit.Framework;
using VContainer;

namespace TreasureHunt.Tests
{
    public class GameMediatorTests
    {
        private class FirstChestWins : Random
        {
            public override int Next(int maxValue) => 0;
        }

        private IObjectResolver _scope;
        private GameMediator _game;
        private Wallet _wallet;
        private GameRound Round => _scope.Resolve<IRoundRepository>().Current;
        private ChestOpeningService _openingService;
        private UniTaskCompletionSource<float> _frame;
        private CancellationToken _token;

        [SetUp]
        public void SetUp()
        {
            var config = new GameConfig(3, 2, 1f, new[] { new RewardOption("Coins", 7, 7) });
            _openingService = new ChestOpeningService(NextFrame);
            _scope = BuildGame(config, new Random(1));
            _game = _scope.Resolve<GameMediator>();
            _wallet = _scope.Resolve<Wallet>();
            _game.Send(new StartRound());
        }

        private IObjectResolver BuildGame(GameConfig config, Random prizeRandom)
        {
            var builder = new ContainerBuilder();
            builder.RegisterInstance(config);
            builder.RegisterInstance<Random>(new FirstChestWins());
            builder.RegisterInstance<IRewardPolicy>(new UniformRewardPolicy(prizeRandom));
            builder.RegisterInstance<IChestOpeningService>(_openingService);
            GameInstaller.Register(builder);
            return builder.Build();
        }

        [TearDown]
        public void TearDown()
        {
            _openingService.Dispose();
            _scope.Dispose();
        }

        // Let each frame finish even after cancellation to exercise late completions.
        private UniTask<float> NextFrame(CancellationToken token)
        {
            _token = token;
            _frame = new UniTaskCompletionSource<float>();
            return _frame.Task;
        }

        [Test]
        public void ReturningToFirstChestIgnoresBothOldCompletions()
        {
            _game.Send(new SelectChest(0));
            _frame.TrySetResult(0.25f);
            var first = _frame;
            var firstToken = _token;
            _game.Send(new SelectChest(1));
            var second = _frame;
            _game.Send(new SelectChest(0));
            Assert.That(firstToken.IsCancellationRequested, Is.True);

            first.TrySetResult(1f);
            second.TrySetResult(1f);
            Assert.That(_openingService.Current.ChestIndex, Is.Zero);
            Assert.That(_openingService.Current.Progress, Is.Zero);
            Assert.That(Round.AttemptsLeft, Is.EqualTo(2));
            Assert.That(Round.GetChest(0), Is.EqualTo(ChestState.Closed));
            Assert.That(_wallet.Balance("Coins"), Is.Zero);

            _frame.TrySetResult(1f);
            Assert.That(Round.State, Is.EqualTo(RoundState.Won));
        }

        [Test]
        public void LastAttemptWinGrantsOnceAndRestartKeepsTheBalance()
        {
            _game.Send(new SelectChest(1));
            _frame.TrySetResult(0.5f);
            _game.Send(new SelectChest(1));
            _game.Send(new StartRound());
            Assert.That(_openingService.Current.Progress, Is.EqualTo(0.5f));
            _frame.TrySetResult(0.5f);
            Assert.That(Round.GetChest(1), Is.EqualTo(ChestState.Empty));
            Assert.That(Round.AttemptsLeft, Is.EqualTo(1));
            _game.Send(new SelectChest(1));
            Assert.That(_openingService.Current, Is.Null);

            _game.Send(new SelectChest(0));
            _frame.TrySetResult(1f);
            Assert.That(Round.State, Is.EqualTo(RoundState.Won));
            Assert.That(Round.AttemptsLeft, Is.EqualTo(1));
            Assert.That(Round.GetChest(0), Is.EqualTo(ChestState.Treasure));
            _game.Send(new SelectChest(0));
            Assert.That(_openingService.Current, Is.Null);
            Assert.That(_wallet.Balance("Coins"), Is.EqualTo(7));

            _game.Send(new StartRound());
            Assert.That(Round.State, Is.EqualTo(RoundState.Ready));
            Assert.That(Round.AttemptsLeft, Is.EqualTo(2));
            Assert.That(Round.GetChest(0), Is.EqualTo(ChestState.Closed));
            Assert.That(_wallet.Balance("Coins"), Is.EqualTo(7));
        }

        [Test]
        public void FinalMissEndsRoundWithoutReward()
        {
            _game.Send(new SelectChest(1));
            _frame.TrySetResult(1f);
            _game.Send(new SelectChest(2));
            _frame.TrySetResult(1f);
            _game.Send(new SelectChest(0));
            Assert.That(_openingService.Current, Is.Null);
            Assert.That(Round.State, Is.EqualTo(RoundState.Lost));
            Assert.That(Round.AttemptsLeft, Is.Zero);
            Assert.That(_wallet.Balance("Coins"), Is.Zero);
        }

        private class LastOption : Random
        {
            public override int Next(int maxValue) => maxValue - 1;
        }

        [Test]
        public void TwoWinsAccumulateTheLastCurrencyAtItsInclusiveMaximum()
        {
            var config = new GameConfig(1, 1, 1, new[] {
                new RewardOption("coins", 10, 20),
                new RewardOption("gems", 1, 5)
            });
            using var second = BuildGame(config, new LastOption());
            var game = second.Resolve<GameMediator>();
            var rewards = second.Resolve<Wallet>();

            for (int round = 0; round < 2; round++)
            {
                game.Send(new StartRound());
                game.Send(new SelectChest(0));
                _frame.TrySetResult(1f);
            }

            Assert.That(rewards.Balance("gems"), Is.EqualTo(10));
            Assert.That(rewards.Balance("coins"), Is.Zero);
        }

        [Test]
        public void WinIsCreditedBeforeTheBoardIsReadAndOldSnapshotsDoNotChange()
        {
            var before = _game.Query(new ReadBoard());
            BoardSnapshot last = null;
            _scope.Resolve<IRoundEvents>().Changed += () => last = _game.Query(new ReadBoard());
            _game.Send(new SelectChest(0));
            Assert.That(last.State, Is.EqualTo(RoundState.Opening));
            Assert.That(last.Payout, Is.Null);
            _frame.TrySetResult(1f);

            Assert.That(last.State, Is.EqualTo(RoundState.Won));
            Assert.That(last.Balance, Is.EqualTo(7));
            Assert.That(before.Chests[0], Is.EqualTo(ChestState.Closed));
            Assert.That(before.Payout, Is.Null);
        }

        [Test]
        public void DuplicateRewardIdsAreRejected()
        {
            var option = new RewardOption("gems", 1, 5);
            Assert.Throws<ArgumentException>(() => new GameConfig(9, 3, 2f, new[] { option, option }));
        }

        [Test]
        public void RevealingAnEmptyChestTwiceCostsOnlyOneAttempt()
        {
            var round = Round;
            Assert.That(round.TrySelect(1), Is.True);
            Assert.That(round.TryReveal(1, out _), Is.True);
            Assert.That(round.TrySelect(1), Is.False);
            Assert.That(round.TryReveal(1, out _), Is.False);
            Assert.That(round.AttemptsLeft, Is.EqualTo(1));
            Assert.That(round.State, Is.EqualTo(RoundState.Ready));
        }

        [Test]
        public void CannotRevealTheTreasureAfterLosing()
        {
            var round = Round;
            round.TrySelect(1);
            round.TryReveal(1, out _);
            round.TrySelect(2);
            round.TryReveal(2, out _);
            Assert.That(round.TrySelect(0), Is.False);

            Assert.That(round.TryReveal(0, out _), Is.False);
            Assert.That(round.State, Is.EqualTo(RoundState.Lost));
            Assert.That(round.GetChest(0), Is.EqualTo(ChestState.Closed));
        }

        [Test]
        public void CannotRevealAnotherChestAfterWinning()
        {
            var round = Round;
            round.TrySelect(0);
            round.TryReveal(0, out _);
            Assert.That(round.TrySelect(1), Is.False);

            Assert.That(round.TryReveal(1, out _), Is.False);
            Assert.That(round.State, Is.EqualTo(RoundState.Won));
            Assert.That(round.AttemptsLeft, Is.EqualTo(2));
            Assert.That(round.GetChest(1), Is.EqualTo(ChestState.Closed));
        }

        [Test]
        public void PausingCancelsTheOpeningForFreeAndNotifiesTheView()
        {
            _game.Send(new SelectChest(0));
            _frame.TrySetResult(0.5f);
            int changes = 0;
            _scope.Resolve<IRoundEvents>().Changed += () => changes++;

            _game.Send(new CancelOpening());
            Assert.That(_token.IsCancellationRequested, Is.True);
            _frame.TrySetCanceled(_token);

            Assert.That(changes, Is.EqualTo(1));
            Assert.That(_openingService.Current, Is.Null);
            Assert.That(Round.GetChest(0), Is.EqualTo(ChestState.Closed));
            Assert.That(Round.AttemptsLeft, Is.EqualTo(2));
            Assert.That(_wallet.Balance("Coins"), Is.Zero);
        }

        [Test]
        public void DisposalCancelsWithoutRevealingTheChest()
        {
            _game.Send(new SelectChest(0));
            _openingService.Dispose();
            Assert.That(_token.IsCancellationRequested, Is.True);
            Assert.That(_openingService.Current, Is.Null);
            _frame.TrySetResult(1f);
            Assert.That(Round.State, Is.EqualTo(RoundState.Opening));
            Assert.That(Round.GetChest(0), Is.EqualTo(ChestState.Closed));
            Assert.That(_wallet.Balance("Coins"), Is.Zero);
        }
    }
}
