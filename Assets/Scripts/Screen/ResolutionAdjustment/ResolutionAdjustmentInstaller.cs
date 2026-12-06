using Ovoshnig.Extensions.VContainer;

namespace Ovoshnig.Screen.ResolutionAdjustment;

[Serializable]
public class ResolutionAdjustmentInstaller : IInstaller
{
    public void Install(IContainerBuilder builder)
    {
        builder.RegisterInstanceInHierarchy<ResolutionAdjustDropdownView>();

        builder.UseEntryPoints(static entryPoints =>
        {
            entryPoints.Add<ResolutionAdjuster>().AsSelf();
            entryPoints.Add<ResolutionAdjusterDropdownViewMediator>();
        });
    }
}
