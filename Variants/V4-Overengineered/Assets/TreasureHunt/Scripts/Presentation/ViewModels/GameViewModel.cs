using System;
using R3;

namespace TreasureHunt
{
    public class GameViewModel : IDisposable
    {
        private readonly GameMediator _mediator;
        private readonly IRoundEvents _events;
        private readonly GameConfig _config;
        private readonly ReactiveProperty<BoardViewModel> _board = new();
        private readonly Subject<(int Index, float Fraction)> _progress = new();

        public Observable<BoardViewModel> Board => _board;
        public Observable<(int Index, float Fraction)> Progress => _progress;

        public GameViewModel(GameMediator mediator, IRoundEvents events, GameConfig config)
        {
            _mediator = mediator;
            _events = events;
            _config = config;
            _events.Changed += Refresh;
        }

        public void StartRound() => _mediator.Send(new StartRound());
        public void SelectChest(int index) => _mediator.Send(new SelectChest(index));
        public void CancelOpening() => _mediator.Send(new CancelOpening());

        public void Tick()
        {
            if (_mediator.Query(new ReadProgress()) is { } operation)
                _progress.OnNext(operation);
        }

        private void Refresh()
        {
            var snapshot = _mediator.Query(new ReadBoard());
            _board.Value = new BoardViewModel(snapshot, _config.MaxAttempts);
        }

        public void Dispose()
        {
            _events.Changed -= Refresh;
            _board.Dispose();
            _progress.Dispose();
        }
    }
}
