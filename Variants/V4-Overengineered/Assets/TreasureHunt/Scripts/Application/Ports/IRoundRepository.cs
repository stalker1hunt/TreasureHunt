namespace TreasureHunt
{
    public interface IRoundRepository
    {
        GameRound Current { get; }
        void Store(GameRound round);
    }
}
