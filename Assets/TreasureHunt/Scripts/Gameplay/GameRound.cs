namespace TreasureHunt
{
    public class GameRound
    {
        private readonly ChestState[] _chests;
        private readonly int _winningIndex;

        public RoundState State { get; private set; }
        public int AttemptsLeft { get; private set; }
        public Reward Reward { get; }

        public GameRound(GameConfig config, int winningIndex, Reward reward)
        {
            _chests = new ChestState[config.ChestCount];
            _winningIndex = winningIndex;
            AttemptsLeft = config.MaxAttempts;
            Reward = reward;
            State = RoundState.Playing;
        }

        public ChestState GetChest(int index) => _chests[index];

        public bool CanOpen(int index) =>
            State == RoundState.Playing && index >= 0 && index < _chests.Length && _chests[index] == ChestState.Closed;

        // True means the reveal was accepted, including an empty chest.
        public bool TryReveal(int index)
        {
            if (!CanOpen(index))
                return false;

            if (index == _winningIndex)
            {
                _chests[index] = ChestState.Treasure;
                State = RoundState.Won;
                return true;
            }

            _chests[index] = ChestState.Empty;
            AttemptsLeft--;
            if (AttemptsLeft == 0)
                State = RoundState.Lost;

            return true;
        }
    }
}
