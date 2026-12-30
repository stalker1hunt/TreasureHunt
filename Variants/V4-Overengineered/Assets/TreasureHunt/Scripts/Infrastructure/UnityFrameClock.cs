using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace TreasureHunt
{
    public static class UnityFrameClock
    {
        public static async UniTask<float> NextFrameAsync(CancellationToken token)
        {
            // The first frame after resume can include time before the player tapped.
            double startedAt = Time.realtimeSinceStartupAsDouble;
            await UniTask.NextFrame(token, cancelImmediately: true);
            return (float)(Time.realtimeSinceStartupAsDouble - startedAt);
        }
    }
}
