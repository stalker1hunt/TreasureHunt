using System;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace TreasureHunt
{
    public class ChestOpeningOperation
    {
        private readonly CancellationTokenSource _cancellation = new();

        public int ChestIndex { get; }
        public float Progress { get; private set; }

        internal ChestOpeningOperation(int chestIndex) => ChestIndex = chestIndex;

        internal void Cancel() => _cancellation.Cancel();

        internal async UniTask RunAsync(float seconds, Func<CancellationToken, UniTask<float>> waitForNextFrame)
        {
            try
            {
                float elapsed = 0;
                while (elapsed < seconds)
                {
                    elapsed += await waitForNextFrame(_cancellation.Token);
                    if (_cancellation.IsCancellationRequested)
                        return;

                    Progress = Math.Min(1f, elapsed / seconds);
                }
            }
            catch (OperationCanceledException) when (_cancellation.IsCancellationRequested)
            {
                return;
            }
            finally
            {
                _cancellation.Dispose();
            }
        }
    }
}
