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
        private GameViewModel _viewModel;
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

            builder.RegisterInstance(settings);
            builder.Register<IConfigBackend, FakeConfigBackend>(Lifetime.Scoped);
            builder.Register<IGameConfigProvider, ConfigPipeline>(Lifetime.Scoped);
            // Defer construction of the game graph until both rules and artwork are ready.
            builder.Register<GameConfig>(_ => _config ??
                throw new InvalidOperationException("Game settings are not ready."), Lifetime.Scoped);
            builder.RegisterInstance(_view);
            // Share one gameplay RNG independently of Unity's global random state.
            // Tests can supply a deterministic generator.
            builder.RegisterInstance(new System.Random());
            builder.Register<IRewardPolicy, UniformRewardPolicy>(Lifetime.Scoped);
            builder.Register<IChestOpeningService>(_ => new ChestOpeningService(UnityFrameClock.NextFrameAsync), Lifetime.Scoped);
            GameInstaller.Register(builder);
            builder.Register<GameViewModel>(Lifetime.Scoped);
            builder.Register<GameBinding>(Lifetime.Scoped);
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

            _viewModel = Container.Resolve<GameViewModel>();
            Container.Resolve<GameBinding>().Bind(settings.ChestSkin, rewards);
        }

        private void Update() => _viewModel?.Tick();

        private void OnApplicationPause(bool paused)
        {
            if (paused)
            {
                _viewModel?.CancelOpening();
                _view?.FinishReward();
            }
        }
    }
}
