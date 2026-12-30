using NUnit.Framework;

namespace TreasureHunt.Tests
{
    public class RoundTests
    {
        private static GameRound NewRound()
        {
            var config = new GameConfig(3, 2, 1, new[] { new RewardOption("coins", 7, 7) });
            return new GameRound(config, 0, new Reward("coins", 7));
        }

        [Test]
        public void ReopeningAnEmptyChestCostsNothing()
        {
            var round = NewRound();
            round.TryReveal(1);
            Assert.That(round.TryReveal(1), Is.False);
            Assert.That(round.State, Is.EqualTo(RoundState.Playing));
            Assert.That(round.AttemptsLeft, Is.EqualTo(1));
        }

        [Test]
        public void FindingTreasureKeepsTheLastAttempt()
        {
            var round = NewRound();
            round.TryReveal(1);
            round.TryReveal(0);
            Assert.That(round.State, Is.EqualTo(RoundState.Won));
            Assert.That(round.AttemptsLeft, Is.EqualTo(1));
        }

        [Test]
        public void FinalMissKeepsTreasureHidden()
        {
            var round = NewRound();
            round.TryReveal(1);
            round.TryReveal(2);
            Assert.That(round.State, Is.EqualTo(RoundState.Lost));
            Assert.That(round.TryReveal(0), Is.False);
            Assert.That(round.TreasureIndex, Is.EqualTo(-1));
        }
    }
}
