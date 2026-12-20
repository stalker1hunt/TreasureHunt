using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using NUnit.Framework;

namespace TreasureHunt.Tests
{
    public class TreasureHuntSessionTests
    {
        private class FirstChestWins : Random
        {
            public override int Next(int maxValue) => 0;
        }

        private TreasureHuntSession _session;
        private RewardService _rewardService;
        private ChestOpeningService _openingService;
        private UniTaskCompletionSource<float> _frame;
        private CancellationToken _token;

        [SetUp]
        public void SetUp()
        {
            var config = new GameConfig(3, 2, 1f, new[] { new RewardOption("Coins", 7, 7) });
            _rewardService = new RewardService(new Random(1));
            _openingService = new ChestOpeningService(NextFrame);
            _session = new TreasureHuntSession(config, new FirstChestWins(), _rewardService, _openingService);
            _session.StartRound();
        }

        [TearDown]
        public void TearDown() => _openingService.Dispose();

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
            _session.SelectChest(0);
            _frame.TrySetResult(0.25f);
            var first = _frame;
            var firstToken = _token;
            _session.SelectChest(1);
            var second = _frame;
            _session.SelectChest(0);
            Assert.That(firstToken.IsCancellationRequested, Is.True);

            first.TrySetResult(1f);
            second.TrySetResult(1f);
            Assert.That(_session.Opening.ChestIndex, Is.Zero);
            Assert.That(_session.Opening.Progress, Is.Zero);
            Assert.That(_session.Round.AttemptsLeft, Is.EqualTo(2));
            Assert.That(_session.Round.GetChest(0), Is.EqualTo(ChestState.Closed));
            Assert.That(_rewardService.Balance("Coins"), Is.Zero);

            _frame.TrySetResult(1f);
            Assert.That(_session.Round.State, Is.EqualTo(RoundState.Won));
        }

        [Test]
        public void LastAttemptWinGrantsOnceAndRestartKeepsTheBalance()
        {
            _session.SelectChest(1);
            _frame.TrySetResult(0.5f);
            _session.SelectChest(1);
            _session.StartRound();
            Assert.That(_session.Opening.Progress, Is.EqualTo(0.5f));
            _frame.TrySetResult(0.5f);
            Assert.That(_session.Round.GetChest(1), Is.EqualTo(ChestState.Empty));
            Assert.That(_session.Round.AttemptsLeft, Is.EqualTo(1));
            _session.SelectChest(1);
            Assert.That(_session.Opening, Is.Null);

            _session.SelectChest(0);
            _frame.TrySetResult(1f);
            Assert.That(_session.Round.State, Is.EqualTo(RoundState.Won));
            Assert.That(_session.Round.AttemptsLeft, Is.EqualTo(1));
            Assert.That(_session.Round.GetChest(0), Is.EqualTo(ChestState.Treasure));
            _session.SelectChest(0);
            Assert.That(_session.Opening, Is.Null);
            Assert.That(_rewardService.Balance("Coins"), Is.EqualTo(7));

            _session.StartRound();
            Assert.That(_session.Round.State, Is.EqualTo(RoundState.Playing));
            Assert.That(_session.Round.AttemptsLeft, Is.EqualTo(2));
            Assert.That(_session.Round.GetChest(0), Is.EqualTo(ChestState.Closed));
            Assert.That(_rewardService.Balance("Coins"), Is.EqualTo(7));
        }

        [Test]
        public void FinalMissEndsRoundWithoutReward()
        {
            _session.SelectChest(1);
            _frame.TrySetResult(1f);
            _session.SelectChest(2);
            _frame.TrySetResult(1f);
            _session.SelectChest(0);
            Assert.That(_session.Opening, Is.Null);
            Assert.That(_session.Round.State, Is.EqualTo(RoundState.Lost));
            Assert.That(_session.Round.AttemptsLeft, Is.Zero);
            Assert.That(_rewardService.Balance("Coins"), Is.Zero);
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
            var rewards = new RewardService(new LastOption());
            var session = new TreasureHuntSession(config, new FirstChestWins(), rewards, _openingService);

            for (int round = 0; round < 2; round++)
            {
                session.StartRound();
                session.SelectChest(0);
                _frame.TrySetResult(1f);
            }

            Assert.That(rewards.Balance("gems"), Is.EqualTo(10));
            Assert.That(rewards.Balance("coins"), Is.Zero);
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
            var round = _session.Round;
            Assert.That(round.TryReveal(1), Is.True);
            Assert.That(round.TryReveal(1), Is.False);
            Assert.That(round.AttemptsLeft, Is.EqualTo(1));
            Assert.That(round.State, Is.EqualTo(RoundState.Playing));
        }

        [Test]
        public void CannotRevealTheTreasureAfterLosing()
        {
            var round = _session.Round;
            round.TryReveal(1);
            round.TryReveal(2);

            Assert.That(round.TryReveal(0), Is.False);
            Assert.That(round.State, Is.EqualTo(RoundState.Lost));
            Assert.That(round.GetChest(0), Is.EqualTo(ChestState.Closed));
        }

        [Test]
        public void CannotRevealAnotherChestAfterWinning()
        {
            var round = _session.Round;
            round.TryReveal(0);

            Assert.That(round.TryReveal(1), Is.False);
            Assert.That(round.State, Is.EqualTo(RoundState.Won));
            Assert.That(round.AttemptsLeft, Is.EqualTo(2));
            Assert.That(round.GetChest(1), Is.EqualTo(ChestState.Closed));
        }

        [Test]
        public void PausingCancelsTheOpeningForFreeAndNotifiesTheView()
        {
            _session.SelectChest(0);
            _frame.TrySetResult(0.5f);
            int changes = 0;
            _session.StateChanged += () => changes++;

            _session.CancelOpening();
            Assert.That(_token.IsCancellationRequested, Is.True);
            _frame.TrySetCanceled(_token);

            Assert.That(changes, Is.EqualTo(1));
            Assert.That(_session.Opening, Is.Null);
            Assert.That(_session.Round.GetChest(0), Is.EqualTo(ChestState.Closed));
            Assert.That(_session.Round.AttemptsLeft, Is.EqualTo(2));
            Assert.That(_rewardService.Balance("Coins"), Is.Zero);
        }

        [Test]
        public void DisposalCancelsWithoutRevealingTheChest()
        {
            _session.SelectChest(0);
            _openingService.Dispose();
            Assert.That(_token.IsCancellationRequested, Is.True);
            Assert.That(_session.Opening, Is.Null);
            _frame.TrySetResult(1f);
            Assert.That(_session.Round.State, Is.EqualTo(RoundState.Playing));
            Assert.That(_rewardService.Balance("Coins"), Is.Zero);
        }
    }
}
