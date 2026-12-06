namespace AngryBirds3D.Composition;

public class CursorMediatorsInstaller : IInstaller
{
    public void Install(IContainerBuilder builder)
    {
        builder.UseEntryPoints(static entryPoints =>
        {
            entryPoints.Add<CursorStateModelSlingshotShooterMediator>();
            entryPoints.Add<CursorStateModelWindowTrackerMediator>();
            entryPoints.Add<CursorStateModelCompletionPanelViewsMediator>();
        });
    }
}
