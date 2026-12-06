using Ovoshnig.Extensions.VContainer;

namespace Ovoshnig.Scene.Switching;

[Serializable]
public class SceneSwitchingInstaller : IInstaller
{
    public void Install(IContainerBuilder builder)
    {
        builder.RegisterInstancesInHierarchy<SceneSwitchPanelView>();

        builder.UseEntryPoints(static entryPoints =>
        {
            entryPoints.Add<SceneSwitchPanelsMediator>();
            entryPoints.Add<SaveStorageSceneSwitchPanelsMediator>();
        });
    }
}
