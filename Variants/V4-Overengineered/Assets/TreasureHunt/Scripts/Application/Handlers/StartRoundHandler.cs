namespace TreasureHunt
{
    public class StartRoundHandler
    {
        private readonly IRoundRepository _rounds;
        private readonly RoundFactory _factory;

        public StartRoundHandler(IRoundRepository rounds, RoundFactory factory)
        {
            _rounds = rounds;
            _factory = factory;
        }

        public bool Handle(StartRound command)
        {
            if (_rounds.Current is { Finished: false })
                return false;

            _rounds.Store(_factory.Create());
            return true;
        }
    }
}
