using System;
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
        private string _settingsError;

        protected override void Configure(IContainerBuilder builder)
        {
            if (!uiDocument)
            {
                Debug.LogError("Assign a UIDocument to GameScope in the Inspector.", this);
                return;
            }

            _view = new GameView(uiDocument, settings);
            if (!settings)
            {
                _settingsError = "Assign Game Settings to the scene.";
                return;
            }

            IGameConfigProvider provider = settings;
            GameConfig config;
            try
            {
                config = provider.Load();
            }
            catch (ArgumentException error)
            {
                _settingsError = error.Message;
                return;
            }

            builder.RegisterInstance(config);
            builder.RegisterInstance(_view);
            // Share one gameplay RNG independently of Unity's global random state.
            // Tests can supply a deterministic generator.
            builder.RegisterInstance(new System.Random());
            builder.Register<IRewardService, RewardService>(Lifetime.Scoped);
            builder.Register<IChestOpeningService>(_ => new ChestOpeningService(), Lifetime.Scoped);
            builder.Register<TreasureHuntSession>(Lifetime.Scoped);
            builder.RegisterEntryPoint<GamePresenter>();
            builder.RegisterBuildCallback(container => _session = container.Resolve<TreasureHuntSession>());
        }

        private void Start()
        {
            // UIDocument builds its visual tree after the scope's Awake.
            if (_settingsError != null)
                _view.ShowError(_settingsError);
        }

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
