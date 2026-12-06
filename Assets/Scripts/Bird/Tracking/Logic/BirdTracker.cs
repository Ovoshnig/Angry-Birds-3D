using AngryBirds3D.Bird.Destruction;
using AngryBirds3D.Bird.Entity;
using AngryBirds3D.Bird.Flight;
using System.Collections.Generic;

namespace AngryBirds3D.Bird.Tracking;

public sealed class BirdTracker : IStartable, IDisposable
{
    private readonly BirdFlyer _birdFlyer;
    private readonly BirdDestroyer _birdDestroyer;
    private readonly ReactiveProperty<int> _birdCount = new();
    private readonly ReactiveProperty<int> _unlaunchedBirdCount = new();
    private readonly CompositeDisposable _disposables = [];

    public BirdTracker(BirdFlyer birdFlyer, BirdDestroyer birdDestroyer,
        IReadOnlyList<BirdEntityView> birdEntityViews)
    {
        _birdFlyer = birdFlyer;
        _birdDestroyer = birdDestroyer;
        _birdCount.Value = birdEntityViews.Count;
        _unlaunchedBirdCount.Value = birdEntityViews.Count;

        BirdsLeft = _birdCount
            .Where(static count => count == 0)
            .Take(1)
            .AsUnitObservable()
            .Share();
    }

    public ReadOnlyReactiveProperty<int> BirdCount => _birdCount;
    public ReadOnlyReactiveProperty<int> UnlaunchedBirdCount => _unlaunchedBirdCount;
    public Observable<Unit> BirdsLeft { get; }
    public bool AnyBirds => _birdCount.Value > 0;
    public bool AnyUnlaunchedBirds => _unlaunchedBirdCount.Value > 0;

    public void Start()
    {
        _birdFlyer.FlightStarted
            .Subscribe(_unlaunchedBirdCount, static (_, unlaunchedBirdCount) => unlaunchedBirdCount.Value--)
            .AddTo(_disposables);

        _birdDestroyer.Destroyed
            .Subscribe(_birdCount, static (_, birdCount) => birdCount.Value--)
            .AddTo(_disposables);
    }

    public void Dispose()
    {
        _disposables.Dispose();
        _birdCount.Dispose();
        _unlaunchedBirdCount.Dispose();
    }
}
