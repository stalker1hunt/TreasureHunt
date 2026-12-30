using System.Collections.Generic;

namespace TreasureHunt
{
    internal static class AvailableChest
    {
        public static bool Matches(IReadOnlyList<ChestState> chests, int? activeIndex, int index) =>
            index >= 0 && index < chests.Count &&
            chests[index] == ChestState.Closed && activeIndex != index;
    }
}
