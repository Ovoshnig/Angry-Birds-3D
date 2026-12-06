using AngryBirds3D.Bird.Points;
using AngryBirds3D.LevelScore.RatingEvaluation;

namespace AngryBirds3D.Composition;

public class RatingEvaluatorBirdDisplayerMediator(RatingEvaluator ratingEvaluator,
    BirdPointsDisplayer birdPointsDisplayer) : Mediator
{
    private readonly RatingEvaluator _ratingEvaluator = ratingEvaluator;
    private readonly BirdPointsDisplayer _birdPointsDisplayer = birdPointsDisplayer;

    protected override void Bind(CompositeDisposable disposables)
    {
        _birdPointsDisplayer.SequenceDisplayCompleted
            .Subscribe(_ratingEvaluator, static (_, ratingEvaluator) => ratingEvaluator.Evaluate())
            .AddTo(disposables);
    }
}
