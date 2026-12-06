namespace AngryBirds3D.Composition;

public class ScoreMediatorsInstaller : IInstaller
{
    public void Install(IContainerBuilder builder)
    {
        builder.UseEntryPoints(static entryPoints =>
        {
            entryPoints.Add<PointsPoolObjectDestroyerMediator>();
            entryPoints.Add<PointsPoolBirdDisplayerMediator>();
            entryPoints.Add<RatingEvaluatorBirdDisplayerMediator>();
            entryPoints.Add<ScoreViewCompletionPanelsMediator>();
        });
    }
}
