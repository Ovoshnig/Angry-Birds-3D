using Ovoshnig.Scene.Switching;

namespace Ovoshnig.Scene.LoadingScreen;

public class SceneSwitchLoadingScreenViewMediator(SceneSwitch sceneSwitch, LoadingScreenView view)
    : UIViewMediator<LoadingScreenView>(view)
{
    private readonly SceneSwitch _sceneSwitch = sceneSwitch;
    private readonly LoadingScreenView _loadingScreenView = view;

    protected override void Bind(CompositeDisposable disposables)
    {
        base.Bind(disposables);

        _sceneSwitch.IsSceneLoading
            .Subscribe(_loadingScreenView, static (isLoading, loadingScreenView) =>
            {
                if (isLoading)
                    loadingScreenView.Show();
                else
                    loadingScreenView.Hide();
            })
            .AddTo(disposables);
    }

    protected override void OnViewEnabled(LoadingScreenView view, CompositeDisposable viewDisposables)
    {
        _sceneSwitch.LoadingProgress
            .Subscribe(view.SetProgress)
            .AddTo(viewDisposables);
    }
}
