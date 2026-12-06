using Ovoshnig.Cursor.Showing;
using Ovoshnig.Screen.SplashScreen;

namespace AngryBirds3D.Composition;

public class CursorShowerSplashScreenDisplayerMediator(SplashScreenDisplayer splashScreenDisplayer)
    : Mediator
{
    private readonly SplashScreenDisplayer _splashScreenDisplayer = splashScreenDisplayer;

    protected override void Bind(CompositeDisposable disposables)
    {
        _splashScreenDisplayer.IsPlaying
            .Subscribe(static isPlaying => CursorShower.SetShowing(!isPlaying))
            .AddTo(disposables);
    }
}
