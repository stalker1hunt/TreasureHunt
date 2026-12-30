namespace TreasureHunt
{
    public class GameRound
    {
        private readonly bool[] _opened;
        private readonly int _winner;

        public int AttemptsLeft { get; private set; }
        public Reward Prize { get; }
        public RoundState State { get; private set; } = RoundState.Playing;
        public int TreasureIndex => State == RoundState.Won ? _winner : -1;

        public GameRound(GameConfig config, int winner, Reward prize)
        {
            _opened = new bool[config.ChestCount];
            _winner = winner;
            AttemptsLeft = config.MaxAttempts;
            Prize = prize;
        }

        public bool IsClosed(int index) => !_opened[index];

        public bool CanOpen(int index) =>
            State == RoundState.Playing && index >= 0 && index < _opened.Length && IsClosed(index);

        public bool TryReveal(int index)
        {
            if (!CanOpen(index))
                return false;

            _opened[index] = true;
            if (index == _winner)
                State = RoundState.Won;
            else
            {
                AttemptsLeft--;
                if (AttemptsLeft == 0)
                    State = RoundState.Lost;
            }
            return true;
        }
    }
}
