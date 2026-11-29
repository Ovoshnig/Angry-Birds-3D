namespace Ovoshnig.GameState.Pause;

[Serializable]
public class GamePauseInstaller : IInstaller
{
    public void Install(IContainerBuilder builder) => builder.Register<GamePauser>(Lifetime.Singleton);
}
