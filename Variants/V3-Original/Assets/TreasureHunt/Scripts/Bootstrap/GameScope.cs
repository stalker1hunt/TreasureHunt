using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UIElements;
using VContainer;
using VContainer.Unity;

namespace TreasureHunt
{
    public class GameScope : LifetimeScope
    {
        [SerializeField] private GameSettings settings;
        [SerializeField] private UIDocument uiDocument;

        private GameView _view;
        private TreasureHuntSession _session;
        private GamePresenter _presenter;
        private GameConfig _config;

        protected override void Configure(IContainerBuilder builder)
        {
            if (!uiDocument)
            {
                Debug.LogError("Assign a UIDocument to GameScope in the Inspector.", this);
                return;
            }

            _view = new GameView(uiDocument);
            if (!settings)
                return;

            builder.RegisterInstance<IGameConfigProvider>(settings);
            // The session and presenter must wait for the same validated snapshot.
            builder.Register<GameConfig>(_ => _config ??
                throw new InvalidOperationException("Game settings are not ready."), Lifetime.Scoped);
            builder.RegisterInstance(_view);
            // Share one gameplay RNG independently of Unity's global random state.
            // Tests can supply a deterministic generator.
            builder.RegisterInstance(new System.Random());
            builder.Register<IRewardService, RewardService>(Lifetime.Scoped);
            builder.Register<IChestOpeningService>(_ => new ChestOpeningService(), Lifetime.Scoped);
            builder.Register<TreasureHuntSession>(Lifetime.Scoped);
            builder.Register<GamePresenter>(Lifetime.Scoped);
        }

        private void Start()
        {
            // UIDocument builds its visual tree after the scope's Awake.
            if (_view == null)
                return;

            if (!settings)
            {
                _view.ShowError("Assign Game Settings to the scene.");
                return;
            }

            StartGameAsync(destroyCancellationToken).Forget();
        }

        private async UniTask StartGameAsync(CancellationToken token)
        {
            _view.ShowLoading();
            var provider = Container.Resolve<IGameConfigProvider>();
            IReadOnlyList<RewardDefinition> rewards;
            try
            {
                var config = await provider.LoadAsync(token);
                await UniTask.SwitchToMainThread(token);
                rewards = settings.ResolveRewards(config);
                _config = config;
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested)
            {
                return;
            }
            catch (Exception error)
            {
                await UniTask.SwitchToMainThread();
                Debug.LogException(error);
                if (!token.IsCancellationRequested)
                    _view.ShowError(error.Message);
                return;
            }

            _session = Container.Resolve<TreasureHuntSession>();
            _presenter = Container.Resolve<GamePresenter>();
            _presenter.Start(settings.ChestSkin, rewards);
        }

        private void Update() => _presenter?.Tick();

        private void OnApplicationPause(bool paused)
        {
            if (paused)
            {
                _session?.CancelOpening();
                _view?.FinishReward();
            }
        }
    }
}
