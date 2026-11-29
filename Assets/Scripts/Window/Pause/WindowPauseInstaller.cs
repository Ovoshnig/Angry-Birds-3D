using Ovoshnig.Extensions.VContainer;

namespace Ovoshnig.Window.Pause;

[Serializable]
public class WindowPauseInstaller : IInstaller
{
    public void Install(IContainerBuilder builder)
    {
        builder.RegisterInstanceInHierarchy<PauseButtonView>();
        builder.RegisterEntryPoint<PauseMenuWindowButtonViewMediator>();
    }
}
