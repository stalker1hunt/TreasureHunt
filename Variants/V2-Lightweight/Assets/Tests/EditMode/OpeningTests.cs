using System;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;

namespace TreasureHunt.Tests
{
    public class OpeningTests
    {
        private class FirstChestWins : Random
        {
            public override int Next(int maxValue) => 0;
        }

        private TreasureHuntGame _game;
        private RewardService _rewards;
        private TaskCompletionSource<bool> _timer;
        private CancellationToken _token;

        [SetUp]
        public void SetUp()
        {
            var config = new GameConfig(3, 2, 1, new[] { new RewardOption("coins", 7, 7) });
            var random = new FirstChestWins();
            _rewards = new RewardService(random);
            _game = new TreasureHuntGame(config, _rewards, random, Wait);
            _game.StartRound();
        }

        // Ignores cancellation on purpose, so an old timer can still finish late.
        private Task Wait(float seconds, Action<float> progress, CancellationToken token)
        {
            _token = token;
            _timer = new TaskCompletionSource<bool>();
            return _timer.Task;
        }

        [Test]
        public void ReturningToTheFirstChestIgnoresOldTimers()
        {
            _ = _game.SelectChestAsync(0);
            var first = _timer;
            var firstToken = _token;
            _ = _game.SelectChestAsync(1);
            var second = _timer;
            _ = _game.SelectChestAsync(0);
            Assert.That(firstToken.IsCancellationRequested, Is.True);

            first.SetResult(true);
            second.SetResult(true);
            Assert.That(_game.OpeningIndex, Is.Zero);
            Assert.That(_game.Round.IsClosed(0), Is.True);
            Assert.That(_game.Round.AttemptsLeft, Is.EqualTo(2));

            _timer.SetResult(true);
            Assert.That(_game.Round.State, Is.EqualTo(RoundState.Won));
            Assert.That(_rewards.Balance("coins"), Is.EqualTo(7));
        }

        [Test]
        public void PausingIsFreeAndTheChestStaysClosed()
        {
            _ = _game.SelectChestAsync(1);
            _game.CancelOpening();
            _timer.SetCanceled();

            Assert.That(_token.IsCancellationRequested, Is.True);
            Assert.That(_game.OpeningIndex, Is.EqualTo(-1));
            Assert.That(_game.Round.IsClosed(1), Is.True);
            Assert.That(_game.Round.AttemptsLeft, Is.EqualTo(2));
        }

        [Test]
        public void TappingTheSameChestKeepsItsTimer()
        {
            _ = _game.SelectChestAsync(1);
            var timer = _timer;
            _ = _game.SelectChestAsync(1);
            Assert.That(_timer, Is.SameAs(timer));

            timer.SetResult(true);
            Assert.That(_game.Round.AttemptsLeft, Is.EqualTo(1));
        }
    }
}
