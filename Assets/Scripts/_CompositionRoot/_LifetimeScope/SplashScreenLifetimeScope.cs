using Ovoshnig.Screen.SplashScreen;

namespace AngryBirds3D.Composition;

public class SplashScreenLifetimeScope : LifetimeScope
{
    protected override void Configure(IContainerBuilder builder)
    {
        builder.RegisterEntryPoint<SplashScreenDisplayer>().AsSelf();
        builder.RegisterEntryPoint<CursorShowerSplashScreenDisplayerMediator>().AsSelf();

        new SceneMediatorsInstaller().Install(builder);
    }
}
