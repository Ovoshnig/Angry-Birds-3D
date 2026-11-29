using Ovoshnig.Extensions.VContainer;

namespace AngryBirds3D.Block.Entity;

[Serializable]
public class BlockEntityInstaller : IInstaller
{
    public void Install(IContainerBuilder builder) => builder.RegisterInstancesInHierarchy<BlockEntityView>();
}
