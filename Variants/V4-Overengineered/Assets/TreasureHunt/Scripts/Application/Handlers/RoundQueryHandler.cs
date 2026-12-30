namespace TreasureHunt
{
    public class RoundQueryHandler
    {
        private readonly IRoundRepository _rounds;
        private readonly Wallet _wallet;
        private readonly IChestOpeningService _timer;

        public RoundQueryHandler(IRoundRepository rounds, Wallet wallet, IChestOpeningService timer)
        {
            _rounds = rounds;
            _wallet = wallet;
            _timer = timer;
        }

        public BoardSnapshot Handle(ReadBoard query) =>
            _rounds.Current == null ? null : new BoardSnapshot(_rounds.Current, _wallet);

        public (int Index, float Progress)? Handle(ReadProgress query)
        {
            var current = _timer.Current;
            return current == null ? null : (current.ChestIndex, current.Progress);
        }
    }
}
