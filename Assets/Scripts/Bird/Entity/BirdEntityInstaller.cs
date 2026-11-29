using Ovoshnig.Extensions.VContainer;

namespace AngryBirds3D.Bird.Entity;

[Serializable]
public class BirdEntityInstaller : IInstaller
{
    public void Install(IContainerBuilder builder) => builder.RegisterInstancesInHierarchy<BirdEntityView>();
}
