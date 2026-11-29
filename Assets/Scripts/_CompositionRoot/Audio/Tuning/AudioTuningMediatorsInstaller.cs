namespace AngryBirds3D.Composition;

public class AudioTuningMediatorsInstaller : IInstaller
{
    public void Install(IContainerBuilder builder) =>
        builder.RegisterEntryPoint<AudioMixerTunerGamePauserMediator>();
}
