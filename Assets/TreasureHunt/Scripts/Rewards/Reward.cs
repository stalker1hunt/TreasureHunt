namespace TreasureHunt
{
    public readonly struct Reward
    {
        public string Id { get; }
        public int Amount { get; }

        public Reward(string id, int amount)
        {
            Id = id;
            Amount = amount;
        }
    }
}
