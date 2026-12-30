using System.Threading;
using Cysharp.Threading.Tasks;

namespace TreasureHunt
{
    public interface IConfigBackend
    {
        UniTask<ConfigDocument> FetchAsync(CancellationToken token);
    }
}
