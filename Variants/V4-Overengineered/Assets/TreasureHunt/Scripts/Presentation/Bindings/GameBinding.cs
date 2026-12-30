using System;
using System.Collections.Generic;
using R3;

namespace TreasureHunt
{
    public class GameBinding : IDisposable
    {
        private readonly GameView _view;
        private readonly GameViewModel _model;
        private readonly GameConfig _config;
        private IDisposable _board;
        private IDisposable _progress;

        public GameBinding(GameView view, GameViewModel model, GameConfig config)
        {
            _view = view;
            _model = model;
            _config = config;
        }

        public void Bind(ChestSkin skin, IReadOnlyList<RewardDefinition> rewards)
        {
            _view.Bind(_config, skin, rewards, _model.StartRound, _model.SelectChest);
            _board = _model.Board.Where(board => board != null).Subscribe(Render);
            _progress = _model.Progress.Subscribe(value => _view.ShowProgress(value.Index, value.Fraction));
        }

        private void Render(BoardViewModel model)
        {
            var board = model.Board;
            _view.ShowAttempts(board.AttemptsLeft, model.MaxAttempts);
            for (int i = 0; i < board.Chests.Count; i++)
                _view.ShowChest(i, board.Chests[i], board.OpeningIndex == i, !model.Finished);

            if (board.Payout.HasValue)
                _view.ShowWin(model.TreasureIndex, board.Payout.Value, board.Balance);
            else
                _view.ShowStatus(model.Status, model.Hint, model.Finished);
        }

        public void Dispose()
        {
            _board?.Dispose();
            _progress?.Dispose();
            _view.Unbind();
        }
    }
}
