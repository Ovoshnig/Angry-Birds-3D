using Ovoshnig.Extensions.VContainer;

namespace Ovoshnig.Scene.Switching;

[Serializable]
public class LegacySceneSwitchingInstaller : IInstaller
{
    public void Install(IContainerBuilder builder)
    {
        builder.RegisterInstancesInHierarchy<SceneSwitchButtonView>();

        builder.UseEntryPoints(static entryPoints =>
        {
            entryPoints.Add<SceneSwitchButtonViewsMediator>();
            entryPoints.Add<SaveStorageSceneButtonViewsMediator>();
        });
    }
}
