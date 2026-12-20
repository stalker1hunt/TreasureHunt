using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using VContainer;
using VContainer.Unity;

namespace TreasureHunt.Tests
{
    // VContainer needs a distinct implementation type to override the scene's GameConfig singleton.
    internal class SwitchingConfig : GameConfig
    {
        public SwitchingConfig() : base(2, 2, 1f, new[] { new RewardOption("coins", 1, 1) }) { }
    }

    public class MainSceneTests
    {
        [UnityTest]
        public IEnumerator SwitchingAndPausingAreFreeAndTheChestCanReopen()
        {
            using (LifetimeScope.Enqueue(builder => builder.RegisterInstance<GameConfig>(new SwitchingConfig())))
            {
                yield return SceneManager.LoadSceneAsync("Main", LoadSceneMode.Additive);
            }
            yield return null;

            var scope = Object.FindFirstObjectByType<GameScope>();
            var session = scope.Container.Resolve<TreasureHuntSession>();
            var root = scope.GetComponent<UIDocument>().rootVisualElement;
            Submit(root.Q<Button>("start"));
            yield return null;

            var chests = root.Query<Button>(className: "chest").ToList();
            Assert.That(chests, Has.Count.EqualTo(2));
            var round = session.Round;
            int attempts = round.AttemptsLeft;
            Submit(chests[0]);
            Assert.That(session.Opening.ChestIndex, Is.Zero);
            Submit(chests[1]);
            Assert.That(session.Opening.ChestIndex, Is.EqualTo(1));
            Assert.That(chests[0].enabledSelf, Is.True);
            Assert.That(chests[1].ClassListContains("opening"), Is.True);

            scope.SendMessage("OnApplicationPause", true);
            Assert.That(session.Opening, Is.Null);
            Assert.That(chests[1].enabledSelf, Is.True);
            Assert.That(chests[1].ClassListContains("opening"), Is.False);
            scope.SendMessage("OnApplicationPause", false);
            yield return null;

            Assert.That(round.AttemptsLeft, Is.EqualTo(attempts));
            Assert.That(round.GetChest(0), Is.EqualTo(ChestState.Closed));
            Assert.That(round.GetChest(1), Is.EqualTo(ChestState.Closed));
            Submit(chests[1]);
            Assert.That(session.Opening.ChestIndex, Is.EqualTo(1));
            yield return new WaitUntil(() => session.Opening == null, System.TimeSpan.FromSeconds(5),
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
            yield return SceneManager.UnloadSceneAsync("Main");
        }
    }
}
