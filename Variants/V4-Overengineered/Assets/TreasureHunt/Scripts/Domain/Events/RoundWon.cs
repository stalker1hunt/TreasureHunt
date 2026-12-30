namespace TreasureHunt
{
    public readonly struct RoundWon
    {
        public Reward Prize { get; }

        internal RoundWon(Reward prize) => Prize = prize;
    }
}
