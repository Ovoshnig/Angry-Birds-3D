using Ovoshnig.Extensions.VContainer;

namespace AngryBirds3D.Bird.Flight;

[Serializable]
public class BirdFlightInstaller : IInstaller
{
    public void Install(IContainerBuilder builder)
    {
        builder.RegisterInstanceInHierarchy<Terrain>();
        builder.Register<BirdFlyer>(Lifetime.Singleton);
    }
}
