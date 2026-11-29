using Ovoshnig.Extensions.VContainer;

namespace AngryBirds3D.Pig.Entity;

[Serializable]
public class PigEntityInstaller : IInstaller
{
    public void Install(IContainerBuilder builder) => builder.RegisterInstancesInHierarchy<PigEntityView>();
}
