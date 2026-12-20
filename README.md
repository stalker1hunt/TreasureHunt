# Treasure Hunt

One of nine chests holds a prize. You have three attempts. Each opening takes two seconds. **Only a completed miss costs an attempt.**

<p>
  <img src="Docs/Start.png" alt="Start screen with the two balances" width="29%">
  <img src="Docs/Opening.png" alt="Opening the second chest after a free switch" width="29%">
  <img src="Docs/Win.png" alt="Winning chest with the payout and the Treasure found message" width="29%">
</p>

## Run in the Editor

1. Install **Unity 6000.3.25f1** and make Git available on your PATH. The first import downloads UniTask and VContainer.
2. Open the project folder in Unity Hub. Open [Main.unity](Assets/TreasureHunt/Scenes/Main.unity), choose a **9:16** Game view and press **Play**.
3. Tap **Start Game**. Find the treasure to win. Three misses end the round. Play as many rounds as you like.

**Try A → B → A within two seconds.** Each switch closes the previous chest for free. Only the last A can open, two seconds after the last tap. Tapping an already opening chest leaves its timer alone.

## Build

Open **File → Build Profiles**. Main is already selected.

- **Android APK.** Switch to **Android**, leave **Build App Bundle** off and click **Build**. Copy the `.apk` to your phone, open it and tap **Install**.
- **Windows.** Switch to **Windows**, click **Build and Run** and select an output folder.

If a target is missing, add its build support in Unity Hub.

## Architecture

![GameView sends input to TreasureHuntSession. The session checks the opening, resolves the round and grants wins. GamePresenter reads the balance and redraws the view.](Docs/Architecture.png)

[GameScope](Assets/TreasureHunt/Scripts/Bootstrap/GameScope.cs) creates one [TreasureHuntSession](Assets/TreasureHunt/Scripts/Gameplay/TreasureHuntSession.cs) per scene through VContainer. **Start Game** creates a new round in the same session. The session picks the winning chest and calls `RewardService.Roll()` to choose the prize.

On a win, [RewardService.Grant](Assets/TreasureHunt/Scripts/Rewards/RewardService.cs) credits the prize and returns control to the session. The session raises `StateChanged`. [GamePresenter](Assets/TreasureHunt/Scripts/Presentation/GamePresenter.cs) reads the updated balance and shows the win.

## Round states

![While playing, a tap starts a timer. Switching restarts it for free. A pause cancels it. An empty chest costs one attempt. The last miss ends the round in Lost, and treasure ends it in Won.](Docs/RoundFlow.png)

[RoundState](Assets/TreasureHunt/Scripts/Gameplay/RoundState.cs) can be `Playing`, `Won` or `Lost`. During `Playing`, [ChestOpeningService](Assets/TreasureHunt/Scripts/Opening/ChestOpeningService.cs) tracks the active timer. The chest stays closed in the round until that timer finishes.

Only then does the session call [GameRound.TryReveal](Assets/TreasureHunt/Scripts/Gameplay/GameRound.cs). A valid reveal returns `true`, even on a miss. A rejected reveal returns `false` and changes nothing.

## Decisions and trade-offs

- **Feature-based layout.** I grouped related code so anyone debugging cancellation can find the service, its interface and the timer in [Opening](Assets/TreasureHunt/Scripts/Opening). I kept a key principle of Clean Architecture. The round rules stay independent of Unity, so I can test them without loading a scene.
- **One active opening.** Cancellation can resume waiting code immediately, so the service clears its current [operation](Assets/TreasureHunt/Scripts/Opening/ChestOpeningOperation.cs) before cancelling it. It checks the operation itself on completion. In A → B → A, the two A taps share an index but have different operations.
- **UniTask.** A `Tick` timer would save a dependency. `UniTask.NextFrame` keeps the wait and cancellation together. Tests can supply frames without waiting two seconds.
- **Pause.** An app pause cancels the opening for free. The round and prize stay the same. A new tap starts a full timer.
- **Rewards.** Balances persist across rounds in memory and reset on app exit. The [animation](Assets/TreasureHunt/Scripts/Presentation/RewardFlightView.cs) only changes the displayed total. Pausing or restarting mid-flight shows the full balance.

## Configuration

Edit [GameSettings](Assets/TreasureHunt/Configs/GameSettings.asset) before Play. Invalid round settings appear on screen at startup.

| Setting | Default | Rule |
| --- | --- | --- |
| Chest Count (N) | 9 | At least one chest, with one winner. |
| Max Attempts (M) | 3 | From 1 to N. |
| Opening Seconds (T) | 2 | Positive duration for each new opening. |
| Rewards | Coins 50–500, Gems 1–15 | Each entry is equally likely. Both amount limits are inclusive. |
| Chest Skin | [Tropical](Assets/TreasureHunt/Configs/Chests/Tropical.asset) | A win overlays the prize and amount on the empty chest sprite. |

**Add a currency.** In [Currencies](Assets/TreasureHunt/Configs/Currencies), select **Create → Treasure Hunt → Reward**. Give it a unique, stable ID, name and icon sprite. Add the asset to **GameSettings → Rewards** and set **Min** and **Max**. Its counter appears automatically the next time you press Play. With three or more currencies the wallet shows icons and balances without names.

The wallet follows `GameConfig.Rewards` in order. Before creating the session, the game matches each active ID to a local name and icon in `GameSettings`. An unknown ID blocks play, shows an error on screen and logs the exception in the Console.

Import icons as **Sprite (2D and UI)** with **Single** and **Full Rect**. Add them to the [Gameplay atlas](Assets/TreasureHunt/Art/Gameplay.spriteatlasv2) and check **Pack Preview**. Keep source sprites uncompressed. The atlas uses BC7 on Windows and ASTC 5×5 on Android and iOS.

**Loading settings.** [GameScope](Assets/TreasureHunt/Scripts/Bootstrap/GameScope.cs) awaits [IGameConfigProvider.LoadAsync](Assets/TreasureHunt/Scripts/Configuration/IGameConfigProvider.cs) once per scene. The local `GameSettings` asset returns a [GameConfig](Assets/TreasureHunt/Scripts/Configuration/GameConfig.cs) immediately. **Start Game** stays disabled while loading. Unloading the scene cancels the request.

**Server settings.** A remote provider could supply the rules and reward IDs using the same interface. Replace the provider registration in `GameScope` and keep `GameSettings` for the local chest skin, currency names and icons. The local payout ranges would then be unused.

## Verification

Open **Window → General → Test Runner** and run both tabs.

- [EditMode](Assets/Tests/EditMode/TreasureHuntSessionTests.cs) covers late completions, cancellation, repeated taps, win and loss rules, reward totals, configuration and disposal.
- [PlayMode](Assets/Tests/PlayMode/MainSceneTests.cs) swaps the provider in Main. It checks delayed loading, cancellation on scene unload, unknown reward IDs, switching and pausing. A Gems-only round verifies the single counter reaches 7.

Minimizing the Windows player preserved all attempts. After restoring it, a new tap took the full two seconds. On an Android emulator, pressing Home preserved the attempt during opening and the full payout during the reward animation.

## How I used AI

- **What AI wrote.** Codex wrote the C# code, UI, tests and documentation, and ran builds and checks. I used ImageGen for art and Gemini and Claude for review.
- **Where I pushed back.** Codex first proposed separate Domain, Application and Infrastructure layers. I thought that was overengineering for this game. We debated what would change if two chests could open at once. I chose a feature-based layout where each operation owns its timer and cancellation, while the service enforces the one-chest limit.
- **What I reviewed and changed.** I reviewed how taps, cancellation and rewards flow through the session. I chose free cancellation on pause, requested service interfaces and changed GameScope to take its UIDocument from the Inspector.
- **One AI mistake.** Codex used the entire frame duration for the timer. Claude caught a case where the first frame after resume included time away and opened a newly selected chest instantly. The fix measures only the time since each wait began.

## Credits

[Lilita One](https://github.com/google/fonts/tree/main/ofl/lilitaone) by Juan Montoreano is licensed under the [SIL Open Font License](Assets/TreasureHunt/Art/OFL.txt).
