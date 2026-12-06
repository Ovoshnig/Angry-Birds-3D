namespace Ovoshnig.GameState.Quitting;

public class GameQuitterButtonViewMediator(GameQuitButtonView view) : UIViewMediator<GameQuitButtonView>(view)
{
    protected override void OnViewEnabled(GameQuitButtonView view, CompositeDisposable viewDisposables)
    {
        view.Clicked
            .Subscribe(static _ => GameQuitter.Quit())
            .AddTo(viewDisposables);
    }
}
