using Ovoshnig.Extensions.VContainer;

namespace AngryBirds3D.LevelScore.RatingShowing;

[Serializable]
public class RatingShowingInstaller : IInstaller
{
    public void Install(IContainerBuilder builder)
    {
        builder.RegisterInstancesInHierarchy<RatingShowerView>();

        builder.UseEntryPoints(static entryPoints =>
        {
            entryPoints.Add<RatingShower>().AsSelf();
            entryPoints.Add<RatingShowerViewsMediator>();
        });
    }
}
