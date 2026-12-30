using System;

namespace TreasureHunt
{
    public class RoundEventBus : IRoundEvents
    {
        public event Action Changed;

        public void PublishChange() => Changed?.Invoke();
    }
}
