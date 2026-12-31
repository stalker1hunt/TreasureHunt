# V1 · Monolith

[All four versions](../../README.md) · [Next · Lightweight](../V2-Lightweight/README.md) · [Try two timers](../../Docs/ParallelOpenings/README.md)

**Start at [MonoTreasureHuntController](Assets/TreasureHunt/Scripts/MonoTreasureHuntController.cs).** This one MonoBehaviour validates the settings, starts each round, runs the opening coroutine and credits the prize. The [four uGUI views](Assets/TreasureHunt/Scripts/Views) draw the board, handle input and animate rewards.

## Run

Open **V1-Monolith** in Unity Hub with **Unity 6000.3.25f1**. Open [Main](Assets/TreasureHunt/Scenes/Main.unity) in portrait and press **Play → Start Game**. The [manifest](Packages/manifest.json) uses only Unity packages.

For Windows, choose **File → Build Profiles → Windows → Build and Run**. For an APK, switch to **Android**, leave **Build App Bundle** off, build, copy the APK to your device and install it.

## Read one turn

1. **StartRound** clears the opened slots, resets attempts and picks the winning index and prize. It keeps the balances.
2. **SelectChest** ignores an opened chest or another tap on the active one. A new valid tap stops the previous coroutine. Each new opening measures time from that tap.
3. **OpenChest** marks the slot as opened only when the timer finishes. A miss costs one attempt. A win credits the wallet immediately.
4. **Render** reads the opened slots and remaining attempts. [GameView](Assets/TreasureHunt/Scripts/Views/GameView.cs) displays the result. [RewardFlightView](Assets/TreasureHunt/Scripts/Views/RewardFlightView.cs) animates the already credited amount.

The controller derives `IsPlaying` from two facts. The player has attempts left and the winning slot is still closed. Before Start, attempts are zero. On pause, the controller stops the timer and keeps all attempts. The timer's lifetime is tied to the scene.

## Change the game

- [GameSettingsSO](Assets/TreasureHunt/Scripts/Configuration/GameSettingsSO.cs) holds the chest count, attempt limit, opening time and direct references to the skin and rewards. Edit [GameSettings.asset](Assets/TreasureHunt/Configs/GameSettings.asset) before Play.
- [ChestSkinSO](Assets/TreasureHunt/Scripts/Configuration/ChestSkinSO.cs) holds the closed and empty sprites.
- [RewardDefinitionSO](Assets/TreasureHunt/Scripts/Configuration/RewardDefinitionSO.cs) stores a currency ID, display name, icon and inclusive payout range. To add Stars, create a **Treasure Hunt → Reward** in [Currencies](Assets/TreasureHunt/Configs/Currencies), fill in those fields and add it to GameSettings. Include the sprite in the [atlas](Assets/TreasureHunt/Art/Gameplay.spriteatlasv2).

The `SO` suffix identifies a ScriptableObject. All uses of the same reward asset share one payout range. [V2](../V2-Lightweight/README.md) moves that range to each game's reward list so a different game can reuse the currency with different payouts.

## Verify in Play

V1 has no test assemblies or Unity Test Framework dependency. Run these checks in the scene.

| Try | Expected result |
| --- | --- |
| Tap A → B → A within two seconds | The last A gets a full timer. Attempts stay at three. |
| Pause during an opening, then return | The chest is closed and the attempt count is unchanged. |
| Set one chest and one attempt before Play | The opening wins. Restart during the flight and check that the prize carries over once. |
| Set nine chests and one attempt, then miss | The board stops accepting taps until the next round. |

The original brief preferred Task or UniTask. This version uses a coroutine to keep cancellation in one component. [Compare the Task version](../V2-Lightweight/Assets/TreasureHunt/Scripts/Gameplay/TreasureHuntGame.cs).

## Text

All labels use TextMeshPro, which ships with Unity's uGUI package. The [font asset](Assets/TreasureHunt/Art/LilitaOne%20SDF.asset) is a static atlas with the printable ASCII characters and a few common symbols. A letter outside that set, for example in a new currency name, falls back to Liberation Sans. To include it, select the font asset, click **Update Atlas Texture**, add the characters and generate it again. The outline and shadow come from the three `LilitaOne SDF` materials next to it. `Assets/TextMesh Pro` holds Unity's standard TMP resources.

The font is [Lilita One](Assets/TreasureHunt/Art/OFL.txt) by Juan Montoreano.
