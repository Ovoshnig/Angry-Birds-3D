namespace AngryBirds3D.Composition;

public class CameraMediatorsInstaller : IInstaller
{
    public void Install(IContainerBuilder builder)
    {
        builder.UseEntryPoints(static entryPoints =>
        {
            entryPoints.Add<CameraSwitchViewBirdFlyerMediator>();
            entryPoints.Add<CameraSwitchViewEggDroppingBirdPowerMediator>();
            entryPoints.Add<CameraSwitchViewLevelTrackerMediator>();
        });
    }
}
