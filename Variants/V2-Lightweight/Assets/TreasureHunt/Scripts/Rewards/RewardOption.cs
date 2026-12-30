namespace TreasureHunt
{
    public readonly struct RewardOption
    {
        public string Id { get; }
        public int Min { get; }
        public int Max { get; }

        public RewardOption(string id, int min, int max)
        {
            Id = id;
            Min = min;
            Max = max;
        }
    }
}
