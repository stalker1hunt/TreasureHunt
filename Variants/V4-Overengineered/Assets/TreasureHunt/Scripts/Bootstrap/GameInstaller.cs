using VContainer;

namespace TreasureHunt
{
    public static class GameInstaller
    {
        public static void Register(IContainerBuilder builder)
        {
            builder.Register<IRoundRepository, InMemoryRoundRepository>(Lifetime.Scoped);
            builder.Register<IRoundEvents, RoundEventBus>(Lifetime.Scoped);
            builder.Register<RoundFactory>(Lifetime.Scoped);
            builder.Register<Wallet>(Lifetime.Scoped);
            builder.Register<RewardPipeline>(Lifetime.Scoped);
            builder.Register<StartRoundHandler>(Lifetime.Scoped);
            builder.Register<SelectChestHandler>(Lifetime.Scoped);
            builder.Register<CancelOpeningHandler>(Lifetime.Scoped);
            builder.Register<CompleteOpeningHandler>(Lifetime.Scoped);
            builder.Register<RoundQueryHandler>(Lifetime.Scoped);
            builder.Register<GameMediator>(Lifetime.Scoped);
        }
    }
}
