namespace TreasureHunt
{
    public class CompleteOpeningHandler
    {
        private readonly IRoundRepository _rounds;
        private readonly RewardPipeline _rewards;

        public CompleteOpeningHandler(IRoundRepository rounds, RewardPipeline rewards)
        {
            _rounds = rounds;
            _rewards = rewards;
        }

        internal bool Handle(CompleteOpening command)
        {
            if (!_rounds.Current.TryReveal(command.Index, out var won))
                return false;

            if (won.HasValue)
                _rewards.Handle(won.Value);
            return true;
        }
    }
}
