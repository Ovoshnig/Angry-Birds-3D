using AngryBirds3D.Bird.Entity;
using Ovoshnig.GameSettings;
using Ovoshnig.ObjectCollision.Collision;

namespace AngryBirds3D.Bird.Destruction;

public sealed class BirdDestroyer(ObjectCollider objectCollider, BirdSettings birdSettings) : IStartable,
    IDisposable
{
    private readonly ObjectCollider _objectCollider = objectCollider;
    private readonly BirdSettings _birdSettings = birdSettings;
    private readonly Subject<BirdEntityView> _destructionStarted = new();
    private readonly Subject<BirdEntityView> _destroyed = new();
    private readonly CompositeDisposable _disposables = [];

    public Observable<BirdEntityView> DestructionStarted => _destructionStarted;
    public Observable<BirdEntityView> Destroyed => _destroyed;

    public void Start()
    {
        _objectCollider.Collided
            .Where(static data => data.EntityView is BirdEntityView entityView
                && !entityView.DestroyerView.IsDestroying)
            .Select(static data => data.EntityView as BirdEntityView)
            .Do(_destructionStarted, static (entityView, destructionStarted) =>
            {
                entityView.DestroyerView.StartDestroying();
                destructionStarted.OnNext(entityView);
            })
            .Delay(TimeSpan.FromSeconds(_birdSettings.DestructionDelay), UnityTimeProvider.Update)
            .Subscribe(_destroyed, static (entityView, destroyed) =>
            {
                if (entityView != null)
                {
                    entityView.DestroyerView.Destroy();
                    destroyed.OnNext(entityView);
                }
            })
            .AddTo(_disposables);
    }

    public void Dispose()
    {
        _disposables.Dispose();

        _destructionStarted.Dispose();
        _destroyed.Dispose();
    }

    public void DestroyImmediate(BirdEntityView birdEntityView)
    {
        if (birdEntityView == null)
            return;

        BirdDestroyerView destroyerView = birdEntityView.DestroyerView;
        destroyerView.StartDestroying();
        _destructionStarted.OnNext(birdEntityView);

        destroyerView.Destroy();
        _destroyed.OnNext(birdEntityView);
    }
}
