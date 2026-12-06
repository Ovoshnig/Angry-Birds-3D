using AngryBirds3D.Bird.Points;
using Ovoshnig.Mediation;

namespace AngryBirds3D.LevelState.Tracking;

public class ClearingPanelViewBirdPointsDisplayerMediator(ClearingPanelView clearingPanelView,
    BirdPointsDisplayer birdPointsDisplayer) : Mediator
{
    private readonly ClearingPanelView _clearingPanelView = clearingPanelView;
    private readonly BirdPointsDisplayer _birdPointsDisplayer = birdPointsDisplayer;

    protected override void Bind(CompositeDisposable disposables)
    {
        _clearingPanelView.Hide();

        _birdPointsDisplayer.SequenceDisplayCompleted
            .Subscribe(_clearingPanelView, static (_, clearingPanelView) => clearingPanelView.Show())
            .AddTo(disposables);
    }
}
