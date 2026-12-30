using System.Collections.Generic;

namespace TreasureHunt
{
    internal class RoundStateMachine
    {
        // A select is legal in either child of Playing. Completion requires Opening.
        private static readonly Dictionary<RoundState, RoundState> Parents = new()
        {
            [RoundState.Ready] = RoundState.Playing,
            [RoundState.Opening] = RoundState.Playing,
            [RoundState.Won] = RoundState.Finished,
            [RoundState.Lost] = RoundState.Finished
        };

        private static readonly Dictionary<(RoundState, RoundSignal), RoundState> Transitions = new()
        {
            [(RoundState.Playing, RoundSignal.Select)] = RoundState.Opening,
            [(RoundState.Opening, RoundSignal.Cancel)] = RoundState.Ready,
            [(RoundState.Opening, RoundSignal.Miss)] = RoundState.Ready,
            [(RoundState.Opening, RoundSignal.LastMiss)] = RoundState.Lost,
            [(RoundState.Opening, RoundSignal.FindTreasure)] = RoundState.Won
        };

        public RoundState State { get; private set; } = RoundState.Ready;

        public bool IsIn(RoundState ancestor)
        {
            var node = State;
            do
            {
                if (node == ancestor)
                    return true;
            } while (Parents.TryGetValue(node, out node));
            return false;
        }

        public bool TryFire(RoundSignal signal)
        {
            var node = State;
            do
            {
                if (Transitions.TryGetValue((node, signal), out var next))
                {
                    State = next;
                    return true;
                }
            } while (Parents.TryGetValue(node, out node));
            return false;
        }
    }
}
