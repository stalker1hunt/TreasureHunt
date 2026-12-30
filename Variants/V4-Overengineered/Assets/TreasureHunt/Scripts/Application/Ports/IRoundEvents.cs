using System;

namespace TreasureHunt
{
    public interface IRoundEvents
    {
        event Action Changed;
        void PublishChange();
    }
}
