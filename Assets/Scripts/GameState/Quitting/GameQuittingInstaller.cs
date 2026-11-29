using Ovoshnig.Extensions.VContainer;

namespace Ovoshnig.GameState.Quitting;

[Serializable]
public class GameQuittingInstaller : IInstaller
{
    public void Install(IContainerBuilder builder)
    {
        builder.RegisterInstanceInHierarchy<GameQuitButtonView>();
        builder.RegisterEntryPoint<GameQuitterButtonViewMediator>();
    }
}
