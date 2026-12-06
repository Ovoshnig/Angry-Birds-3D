using Ovoshnig.Extensions.VContainer;

namespace AngryBirds3D.LevelScore.RecordRating;

[Serializable]
public class RecordRatingInstaller : IInstaller
{
    public void Install(IContainerBuilder builder)
    {
        builder.RegisterInstanceInHierarchy<RecordRatingView>();

        builder.UseEntryPoints(static entryPoints =>
        {
            entryPoints.Add<RecordRatingSaver>().AsSelf();
            entryPoints.Add<RecordRatingSaverViewMediator>();
        });
    }
}
