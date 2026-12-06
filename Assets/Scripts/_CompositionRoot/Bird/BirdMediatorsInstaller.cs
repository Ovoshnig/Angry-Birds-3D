namespace AngryBirds3D.Composition;

public class BirdMediatorsInstaller : IInstaller
{
    public void Install(IContainerBuilder builder)
    {
        builder.UseEntryPoints(static entryPoints =>
        {
            entryPoints.Add<BirdFlyerSlingshotShooterMediator>();
            entryPoints.Add<BirdPointsDisplayerLevelTrackerMediator>();
        });
    }
}
