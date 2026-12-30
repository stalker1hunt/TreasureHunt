using System;

namespace TreasureHunt
{
    public interface IChestOpeningService
    {
        ChestOpeningOperation Current { get; }
        void Open(int index, float seconds, Action<int> reveal);
        bool CancelCurrent();
    }
}
