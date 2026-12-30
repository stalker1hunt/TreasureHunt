using System.Threading;
using Cysharp.Threading.Tasks;

namespace TreasureHunt
{
    public class ConfigPipeline : IGameConfigProvider
    {
        private readonly IConfigBackend _backend;

        public ConfigPipeline(IConfigBackend backend) => _backend = backend;

        public async UniTask<GameConfig> LoadAsync(CancellationToken cancellationToken)
        {
            var document = await _backend.FetchAsync(cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            return new GameConfig(document.ChestCount, document.MaxAttempts,
                document.OpeningSeconds, document.Rewards);
        }
    }
}
