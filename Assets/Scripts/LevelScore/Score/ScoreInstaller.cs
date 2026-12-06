using Ovoshnig.Extensions.VContainer;

namespace AngryBirds3D.LevelScore.Score;

[Serializable]
public class ScoreInstaller : IInstaller
{
    public void Install(IContainerBuilder builder)
    {
        builder.RegisterInstanceInHierarchy<ScoreView>();
        builder.Register<ScoreModel>(Lifetime.Singleton);

        builder.UseEntryPoints(static entryPoints =>
        {
            entryPoints.Add<ScoreModelViewMediator>();
            entryPoints.Add<ScoreModelPointsPoolMediator>();
        });
    }
}
