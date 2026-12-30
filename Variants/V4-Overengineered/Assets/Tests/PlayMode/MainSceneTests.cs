using System.Collections;
using System.Text.RegularExpressions;
using System.Threading;
using Cysharp.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using VContainer;
using VContainer.Unity;

namespace TreasureHunt.Tests
{
    internal class TestConfigProvider : IGameConfigProvider
    {
        public readonly UniTaskCompletionSource<GameConfig> Result = new();
        public CancellationToken Token { get; private set; }

        public UniTask<GameConfig> LoadAsync(CancellationToken cancellationToken)
        {
            Token = cancellationToken;
            return Result.Task;
        }
    }

    public class MainSceneTests
    {
        private static IEnumerator LoadMain(TestConfigProvider provider)
        {
            using (LifetimeScope.Enqueue(builder => builder.RegisterInstance<IGameConfigProvider>(provider)))
            {
                yield return SceneManager.LoadSceneAsync("Main", LoadSceneMode.Additive);
            }
            yield return null;
        }

        [UnityTest]
        public IEnumerator SceneCanStartWithItsOwnBackendAndArt()
        {
            yield return SceneManager.LoadSceneAsync("Main", LoadSceneMode.Additive);
            var scope = Object.FindFirstObjectByType<GameScope>();
            var root = scope.GetComponent<UIDocument>().rootVisualElement;
            yield return new WaitUntil(() => root.Q("board").childCount > 0, System.TimeSpan.FromSeconds(5),
                () => Assert.Fail("The default backend did not populate the board."));
            var config = scope.Container.Resolve<GameConfig>();
            Assert.That(root.Q("wallet").childCount, Is.EqualTo(config.Rewards.Count));
            Submit(root.Q<Button>("start"));
            Assert.That(scope.Container.Resolve<IRoundRepository>().Current.State, Is.EqualTo(RoundState.Ready));
        }

        [UnityTest]
        public IEnumerator StartWaitsForConfigAndOnlyTheConfiguredCurrencyIsShownAndCredited()
        {
            var provider = new TestConfigProvider();
            yield return LoadMain(provider);
            var root = Object.FindFirstObjectByType<GameScope>().GetComponent<UIDocument>().rootVisualElement;
            var wallet = root.Q("wallet");
            var start = root.Q<Button>("start");
            Assert.That(start.enabledSelf, Is.False);
            Assert.That(wallet.childCount, Is.Zero);
            Assert.That(root.Q("board").childCount, Is.Zero);

            provider.Result.TrySetResult(new GameConfig(1, 1, 0.05f, new[] { new RewardOption("gems", 7, 7) }));
            yield return null;
            Assert.That(start.enabledSelf, Is.True);
            Assert.That(wallet.childCount, Is.EqualTo(1));
            Assert.That(wallet.Q<Label>(className: "counter-name").text, Is.EqualTo("Gems"));

            Submit(start);
            yield return null;
            Submit(root.Q<Button>(className: "chest"));
            var balance = wallet.Q<Label>(className: "counter-value");
            yield return new WaitUntil(() => balance.text == "7", System.TimeSpan.FromSeconds(5),
                () => Assert.Fail("The Gems counter did not show the payout."));
        }

        [UnityTest]
        public IEnumerator UnloadingCancelsThePendingConfigLoad()
        {
            var provider = new TestConfigProvider();
            yield return LoadMain(provider);
            yield return SceneManager.UnloadSceneAsync("Main");
            Assert.That(provider.Token.IsCancellationRequested, Is.True);
            // Even a provider that ignores cancellation can finish after the scene is gone.
            provider.Result.TrySetResult(new GameConfig(1, 1, 1f, new[] { new RewardOption("coins", 1, 1) }));
            yield return null;
        }

        [UnityTest]
        public IEnumerator UnknownRewardShowsAnErrorBeforePlay()
        {
            var provider = new TestConfigProvider();
            provider.Result.TrySetResult(new GameConfig(1, 1, 1f,
                new[] { new RewardOption("coins", 1, 1), new RewardOption("unknown", 1, 1) }));
            LogAssert.Expect(LogType.Exception, new Regex("ArgumentException: .*'unknown'"));
            yield return LoadMain(provider);
            var root = Object.FindFirstObjectByType<GameScope>().GetComponent<UIDocument>().rootVisualElement;
            Assert.That(root.Q("screen").ClassListContains("error"), Is.True);
            Assert.That(root.Q<Label>("hint").text, Does.Contain("unknown"));
            Assert.That(root.Q("wallet").childCount, Is.Zero);
            Assert.That(root.Q("board").childCount, Is.Zero);
        }

        [UnityTest]
        public IEnumerator SwitchingAndPausingAreFreeAndTheChestCanReopen()
        {
            var provider = new TestConfigProvider();
            provider.Result.TrySetResult(new GameConfig(2, 2, 1f, new[] { new RewardOption("coins", 1, 1) }));
            yield return LoadMain(provider);

            var scope = Object.FindFirstObjectByType<GameScope>();
            var rounds = scope.Container.Resolve<IRoundRepository>();
            var openings = scope.Container.Resolve<IChestOpeningService>();
            var root = scope.GetComponent<UIDocument>().rootVisualElement;
            Submit(root.Q<Button>("start"));
            yield return null;

            var chests = root.Query<Button>(className: "chest").ToList();
            Assert.That(chests, Has.Count.EqualTo(2));
            var round = rounds.Current;
            int attempts = round.AttemptsLeft;
            Submit(chests[0]);
            Assert.That(openings.Current.ChestIndex, Is.Zero);
            Submit(chests[1]);
            Assert.That(openings.Current.ChestIndex, Is.EqualTo(1));
            Assert.That(chests[0].enabledSelf, Is.True);
            Assert.That(chests[1].ClassListContains("opening"), Is.True);

            scope.SendMessage("OnApplicationPause", true);
            Assert.That(openings.Current, Is.Null);
            Assert.That(chests[1].enabledSelf, Is.True);
            Assert.That(chests[1].ClassListContains("opening"), Is.False);
            scope.SendMessage("OnApplicationPause", false);
            yield return null;

            Assert.That(round.AttemptsLeft, Is.EqualTo(attempts));
            Assert.That(round.GetChest(0), Is.EqualTo(ChestState.Closed));
            Assert.That(round.GetChest(1), Is.EqualTo(ChestState.Closed));
            Submit(chests[1]);
            Assert.That(openings.Current.ChestIndex, Is.EqualTo(1));
            yield return new WaitUntil(() => openings.Current == null, System.TimeSpan.FromSeconds(5),
                () => Assert.Fail("The resumed opening did not finish."));

            Assert.That(round.GetChest(0), Is.EqualTo(ChestState.Closed));
            Assert.That(round.GetChest(1), Is.Not.EqualTo(ChestState.Closed));
            int cost = round.GetChest(1) == ChestState.Empty ? 1 : 0;
            Assert.That(round.AttemptsLeft, Is.EqualTo(attempts - cost));
            Assert.That(chests[1].ClassListContains("opening"), Is.False);
        }

        private static void Submit(Button button)
        {
            using var submit = NavigationSubmitEvent.GetPooled();
            submit.target = button;
            button.SendEvent(submit);
        }

        [UnityTearDown]
        public IEnumerator UnloadMain()
        {
            if (SceneManager.GetSceneByName("Main").isLoaded)
                yield return SceneManager.UnloadSceneAsync("Main");
        }
    }
}
