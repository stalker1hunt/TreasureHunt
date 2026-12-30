using System;

namespace TreasureHunt
{
    public class SelectChestHandler
    {
        private readonly IRoundRepository _rounds;
        private readonly IChestOpeningService _timer;
        private readonly GameConfig _config;

        public SelectChestHandler(IRoundRepository rounds, IChestOpeningService timer, GameConfig config)
        {
            _rounds = rounds;
            _timer = timer;
            _config = config;
        }

        public bool Handle(SelectChest command, Action<int> completed)
        {
            // A tap on an empty or already opening chest cannot disturb the timer.
            if (_rounds.Current?.TrySelect(command.Index) != true)
                return false;

            _timer.Open(command.Index, _config.OpeningSeconds, completed);
            return true;
        }
    }
}
