using System.Threading;
using Cysharp.Threading.Tasks;

namespace TreasureHunt
{
    public interface IGameConfigProvider
    {
        UniTask<GameConfig> LoadAsync(CancellationToken cancellationToken);
    }
}
