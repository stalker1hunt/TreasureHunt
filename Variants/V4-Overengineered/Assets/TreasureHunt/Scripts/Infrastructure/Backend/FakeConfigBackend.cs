using System.Threading;
using Cysharp.Threading.Tasks;

namespace TreasureHunt
{
    public class FakeConfigBackend : IConfigBackend
    {
        private readonly GameSettings _settings;

        public FakeConfigBackend(GameSettings settings) => _settings = settings;

        public async UniTask<ConfigDocument> FetchAsync(CancellationToken token)
        {
            // Make the bootstrap cross an actual async boundary without requiring a network.
            await UniTask.NextFrame(token, cancelImmediately: true);
            return _settings.Export();
        }
    }
}
