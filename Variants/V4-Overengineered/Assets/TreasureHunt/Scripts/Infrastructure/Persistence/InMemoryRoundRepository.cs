namespace TreasureHunt
{
    public class InMemoryRoundRepository : IRoundRepository
    {
        public GameRound Current { get; private set; }

        public void Store(GameRound round) => Current = round;
    }
}
