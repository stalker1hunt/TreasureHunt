using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace TreasureHunt
{
    public class ChestOpeningService : IChestOpeningService, IDisposable
    {
        private readonly Func<CancellationToken, UniTask<float>> _waitForNextFrame;

        public ChestOpeningOperation Current { get; private set; }

        public ChestOpeningService(Func<CancellationToken, UniTask<float>> waitForNextFrame = null)
        {
            _waitForNextFrame = waitForNextFrame ?? NextFrameAsync;
        }

        public void Open(int index, float seconds, Action<int> reveal)
        {
            CancelCurrent();
            Current = new ChestOpeningOperation(index);
            OpenAsync(Current, seconds, reveal).Forget();
        }

        private async UniTask OpenAsync(ChestOpeningOperation operation, float seconds, Action<int> reveal)
        {
            await operation.RunAsync(seconds, _waitForNextFrame);

            // A → B → A reuses a chest index, but each selection has its own operation.
            if (Current != operation)
                return;

            Current = null;
            reveal(operation.ChestIndex);
        }

        public bool CancelCurrent()
        {
            if (Current == null)
                return false;

            // Cancellation can resume OpenAsync immediately.
            var previous = Current;
            Current = null;
            previous.Cancel();
            return true;
        }

        private static async UniTask<float> NextFrameAsync(CancellationToken token)
        {
            // The first frame after resume can include time before the player tapped.
            double startedAt = Time.realtimeSinceStartupAsDouble;
            await UniTask.NextFrame(token, cancelImmediately: true);
            return (float)(Time.realtimeSinceStartupAsDouble - startedAt);
        }

        public void Dispose() => CancelCurrent();
    }
}
