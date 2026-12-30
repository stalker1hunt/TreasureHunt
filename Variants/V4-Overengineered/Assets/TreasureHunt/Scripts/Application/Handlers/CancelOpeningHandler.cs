namespace TreasureHunt
{
    public class CancelOpeningHandler
    {
        private readonly IRoundRepository _rounds;
        private readonly IChestOpeningService _timer;

        public CancelOpeningHandler(IRoundRepository rounds, IChestOpeningService timer)
        {
            _rounds = rounds;
            _timer = timer;
        }

        public bool Handle(CancelOpening command)
        {
            if (_rounds.Current?.TryCancel() != true)
                return false;

            _timer.CancelCurrent();
            return true;
        }
    }
}
