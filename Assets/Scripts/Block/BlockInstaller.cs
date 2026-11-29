using AngryBirds3D.Block.Entity;
using AngryBirds3D.Block.Particle;

namespace AngryBirds3D.Block;

[Serializable]
public class BlockInstaller : IInstaller
{
    [SerializeField] private BlockEntityInstaller _entityInstaller;
    [SerializeField] private BlockParticleInstaller _particleInstaller;

    public void Install(IContainerBuilder builder)
    {
        _entityInstaller.Install(builder);
        _particleInstaller.Install(builder);
    }
}
