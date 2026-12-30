namespace TreasureHunt
{
    public class GameRound
    {
        private readonly ChestState[] _chests;
        private readonly int _winningIndex;
        private readonly RoundStateMachine _machine = new();

        public RoundState State => _machine.State;
        public bool Finished => _machine.IsIn(RoundState.Finished);
        public int ChestCount => _chests.Length;
        public int? OpeningIndex { get; private set; }
        public int AttemptsLeft { get; private set; }
        public Reward Reward { get; }

        internal GameRound(GameConfig config, int winningIndex, Reward reward)
        {
            _chests = new ChestState[config.ChestCount];
            _winningIndex = winningIndex;
            AttemptsLeft = config.MaxAttempts;
            Reward = reward;
        }

        public ChestState GetChest(int index) => _chests[index];

        public bool TrySelect(int index)
        {
            if (!AvailableChest.Matches(_chests, OpeningIndex, index) || !_machine.TryFire(RoundSignal.Select))
                return false;

            OpeningIndex = index;
            return true;
        }

        public bool TryCancel()
        {
            if (!_machine.TryFire(RoundSignal.Cancel))
                return false;

            OpeningIndex = null;
            return true;
        }

        public bool TryReveal(int index, out RoundWon? won)
        {
            won = null;
            if (OpeningIndex != index)
                return false;

            bool treasure = index == _winningIndex;
            var miss = AttemptsLeft == 1 ? RoundSignal.LastMiss : RoundSignal.Miss;
            if (!_machine.TryFire(treasure ? RoundSignal.FindTreasure : miss))
                return false;

            OpeningIndex = null;
            _chests[index] = treasure ? ChestState.Treasure : ChestState.Empty;
            if (treasure)
                won = new RoundWon(Reward);
            else
                AttemptsLeft--;
            return true;
        }
    }
}
