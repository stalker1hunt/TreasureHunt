# Four implementation costs

[Project index](../../README.md) · [Two-timer change](../ParallelOpenings/README.md) · [Raw measurements](Windows.csv)

The same tap starts four different call paths. To compare the controllers, look at V1 and V2 together. To compare the use of services and layers, look at V3 and V4 together. Moving between these pairs also changes the UI framework, the frame wait and the package set.

## Where the code lives

| Metric | [V1](../../Variants/V1-Monolith/README.md) | [V2](../../Variants/V2-Lightweight/README.md) | [V3](../../Variants/V3-Original/README.md) | [V4](../../Variants/V4-Overengineered/README.md) |
| --- | ---: | ---: | ---: | ---: |
| Runtime C# files | 8 | 16 | 24 | 57 |
| Classes | 8 | 12 | 16 | 37 |
| Interfaces | 0 | 0 | 3 | 7 |
| Structs | 0 | 3 | 3 | 10 |
| Enums | 0 | 1 | 2 | 3 |
| Gameplay, config and wiring lines | 201 | 269 | 461 | 885 |
| Presentation lines | 287 | 384 | 438 | 497 |
| Total runtime C# lines | 488 | 653 | 899 | 1,382 |
| Test C# lines | 0 | 113 | 315 | 371 |
| Direct third-party runtime packages | 0 | 0 | 2 | 3 |
| Runtime files changed for two timers | 3 | 5 | 7 | 20 |

Counts cover project-owned C# files. Lines exclude blank lines and lines beginning with `//` after indentation. They include declarations, braces and imports. Presentation counts the `Views` folders in V1 and V2, the `Presentation` folders in V3 and V4, and V2’s `GamePresenter`, which also runs the frame timer. Assets, scene YAML, UXML, USS and generated or package code are excluded. V1 combines presentation decisions and game rules in the controller, so its presentation number understates the work required to build its interface.

### Read one change in each version

| Decision | V1 | V2 | V3 | V4 |
| --- | --- | --- | --- | --- |
| Who can accept a tap? | [Controller](../../Variants/V1-Monolith/Assets/TreasureHunt/Scripts/MonoTreasureHuntController.cs) | [Game and round](../../Variants/V2-Lightweight/Assets/TreasureHunt/Scripts/Gameplay/TreasureHuntGame.cs) | [Session](../../Variants/V3-Original/Assets/TreasureHunt/Scripts/Gameplay/TreasureHuntSession.cs) | [Command handler](../../Variants/V4-Overengineered/Assets/TreasureHunt/Scripts/Application/Handlers/SelectChestHandler.cs) |
| Where does cancellation happen? | Coroutine handle | Token per selection | [Operation](../../Variants/V3-Original/Assets/TreasureHunt/Scripts/Opening/ChestOpeningOperation.cs) | [Opening service](../../Variants/V4-Overengineered/Assets/TreasureHunt/Scripts/Application/Opening/ChestOpeningService.cs) |
| What records a win? | The winning slot is open | [RoundState.Won](../../Variants/V2-Lightweight/Assets/TreasureHunt/Scripts/Gameplay/GameRound.cs) | [Round rules](../../Variants/V3-Original/Assets/TreasureHunt/Scripts/Gameplay/GameRound.cs) | [State hierarchy](../../Variants/V4-Overengineered/Assets/TreasureHunt/Scripts/Domain/StateMachine/RoundStateMachine.cs) |
| Who credits a prize? | Controller dictionary | [RewardService](../../Variants/V2-Lightweight/Assets/TreasureHunt/Scripts/Rewards/RewardService.cs) | [RewardService](../../Variants/V3-Original/Assets/TreasureHunt/Scripts/Rewards/RewardService.cs) | [Reward pipeline](../../Variants/V4-Overengineered/Assets/TreasureHunt/Scripts/Application/Rewards/RewardPipeline.cs) |

For this exact game, I would start with V2. It keeps the rules and cancellation testable without a scene and requires no third-party runtime packages. The [project index](../../README.md#which-one-would-i-pick) lists when each of the others fits better. V3 demonstrates an additional capability with a concrete test. Its [provider substitution test](../../Variants/V3-Original/Assets/Tests/PlayMode/MainSceneTests.cs) delays startup and changes which currency appears. V4 gives a separate owner to each request, state transition and query. That choice spread the parallel-opening change across 20 runtime files.

**Board layout.** All four versions display the default nine chests in a 3 × 3 grid. Try three chests to see a small layout difference. The uGUI grid in V1 and V2 starts the last row on the left. The UI Toolkit rows in V3 and V4 center the last chest.

## Android builds

| Build | V1 | V2 | V3 | V4 |
| --- | ---: | ---: | ---: | ---: |
| Signed APK size, MiB | 23.867 | 24.030 | 25.258 | 26.502 |

Unity 6000.3.25f1 built all four APKs using IL2CPP and ARM64. Each build reported zero errors and zero warnings. Android SDK tools verified each signature, package ID and ABI. These checks cover packaging only. No Android runtime measurements were taken. The V1 and V2 sizes include TextMeshPro, which added about 1.3 MiB to each. The shared application ID means that installing another version can replace the previous one.

## Windows player measurements

| Measurement | V1 | V2 | V3 | V4 |
| --- | ---: | ---: | ---: | ---: |
| Win64 release BuildReport size, MiB | 92.987 | 92.999 | 92.019 | 92.845 |
| Start button and counters ready, median ms | 173 | 167 | 334 | 285 |
| Observed range, ms | 158–193 | 162–193 | 278–390 | 282–365 |
| Allocated Unity memory at idle, MiB | 43.16 | 43.18 | 41.70 | 41.71 |
| Idle managed allocation, B/frame | 0 | 0 | 0 | 0 |
| Opening managed allocation, B/frame | 0 | 193.6 | 154.8 | 154.8 |

**Scope.** Unity 6000.3.25f1, Windows 11 x64, Ryzen 9 7900X, RTX 4070 Ti SUPER, Direct3D 11, Mono. Only Main was included. Size is the result of BuildPipeline with BuildOptions.None. Runtime measurements came from separate development players with a temporary probe, in batch mode at 540 × 960 with a 60 FPS target. V1 and V2 were measured again after their move from legacy uGUI text to TextMeshPro, with a rebuilt probe that follows the steps below. V3 and V4 retain the original measurements. As a check, the rebuilt probe also ran the legacy-text V1. The release size matched the earlier build exactly. The median startup was 97 ms and the idle memory 40.45 MiB, against 129 ms and 39.82 MiB from the first probe. TextMeshPro therefore added about 2.9 MiB to the V1 build and 2.7 MiB to its idle memory. The extra build size is the font atlas and Unity’s standard TMP resources. Other builds ran on the same desktop during sampling. Use the ranges when reading the results. These runs cannot isolate the cost of a particular package or predict frame rate on Android.

**Repeating the measurements.** The [CSV](Windows.csv) holds three launches per version. For each metric, the table shows the median of the three samples. Each launch used the same input sequence.

1. At the end of the first frame with an enabled Start button and two visible counters, record `Time.realtimeSinceStartupAsDouble` in milliseconds. The CSV also includes process time separately.
2. Enter the round. Let the player settle for 60 frames. Check `ProfilerRecorder` with a known 100,000-byte array allocation. The measured sample was 100,032 bytes. After another ten frames, sample **GC Allocated In Frame** over 120 idle frames and read `Profiler.GetTotalAllocatedMemoryLong()`. The latter measures memory tracked by Unity.
3. Tap A → B → A, then invoke the Unity pause and resume callbacks. Verify three attempts remain. Time a new complete opening from the next tap. Average managed allocations over 40 frames during that opening. The zero in V1 applies only to this interval, after starting the coroutine.
4. Play to a win or loss, verify the payout and restart. All 12 runs passed. Openings after pause took 2.000–2.018 seconds. These were synthetic button events and Unity pause messages. Real device suspension, touch input, rendering cost and battery use need separate checks.

Screenshots in the project index come from separate capture runs. The probes rendered into a texture for capture. They are absent from the release players and all four project folders.
