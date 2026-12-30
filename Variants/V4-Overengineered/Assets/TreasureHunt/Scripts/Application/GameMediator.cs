namespace TreasureHunt
{
    public class GameMediator
    {
        private readonly StartRoundHandler _start;
        private readonly SelectChestHandler _select;
        private readonly CancelOpeningHandler _cancel;
        private readonly CompleteOpeningHandler _complete;
        private readonly RoundQueryHandler _queries;
        private readonly IRoundEvents _events;

        public GameMediator(StartRoundHandler start, SelectChestHandler select, CancelOpeningHandler cancel,
            CompleteOpeningHandler complete, RoundQueryHandler queries, IRoundEvents events)
        {
            _start = start;
            _select = select;
            _cancel = cancel;
            _complete = complete;
            _queries = queries;
            _events = events;
        }

        public void Send(StartRound command) => PublishIfAccepted(_start.Handle(command));
        public void Send(SelectChest command) => PublishIfAccepted(_select.Handle(command, Complete));
        public void Send(CancelOpening command) => PublishIfAccepted(_cancel.Handle(command));
        public BoardSnapshot Query(ReadBoard query) => _queries.Handle(query);
        public (int Index, float Progress)? Query(ReadProgress query) => _queries.Handle(query);

        private void Complete(int index) => PublishIfAccepted(_complete.Handle(new CompleteOpening(index)));

        private void PublishIfAccepted(bool accepted)
        {
            if (accepted)
                _events.PublishChange();
        }
    }
}
