using Ovoshnig.Extensions.VContainer;

namespace Ovoshnig.Window.Window;

[Serializable]
public class PauseMenuWindowInstaller : IInstaller
{
    public void Install(IContainerBuilder builder)
    {
        builder.RegisterInstanceInHierarchy<WindowView>();

        builder.UseEntryPoints(static entryPoints =>
        {
            entryPoints.Add<PauseMenuWindow>().AsSelf().As<Window>();
            entryPoints.Add<WindowMediator>();
        });
    }
}
