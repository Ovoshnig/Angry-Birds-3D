namespace AngryBirds3D.Composition;

public class AudioSFXMediatorsInstaller : IInstaller
{
    public void Install(IContainerBuilder builder)
    {
        builder.UseEntryPoints(static entryPoints =>
        {
            entryPoints.Add<SFXPlayerPoolLevelTrackerMediator>();
            entryPoints.Add<SFXPlayerPoolClearingPanelViewMediator>();
            entryPoints.Add<SFXPlayerPoolSlingshotShooterMediator>();
            entryPoints.Add<SFXPlayerPoolBirdColliderMediator>();
            entryPoints.Add<SFXPlayerPoolBirdDestroyerMediator>();
            entryPoints.Add<SFXPlayerPoolBirdPowerActivatorMediator>();
            entryPoints.Add<SFXPlayerPoolBirdExploderMediator>();
            entryPoints.Add<SFXPlayerPoolObjectDestroyerMediator>();
        });
    }
}
