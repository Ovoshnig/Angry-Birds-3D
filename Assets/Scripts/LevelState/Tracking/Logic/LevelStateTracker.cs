using AngryBirds3D.Bird.Tracking;
using AngryBirds3D.Camera.Switching;
using AngryBirds3D.Pig.Tracking;

namespace AngryBirds3D.LevelState.Tracking;

public sealed class LevelStateTracker : IPostStartable, IDisposable
{
    private readonly Subject<Unit> _started = new();

    public LevelStateTracker(StartCameraSwitch startCameraSwitch, ActivityTracker activityTracker,
        BirdTracker birdTracker, PigTracker pigTracker)
    {
        Observable<Unit> clearedSource = Observable.Merge(
            activityTracker.CalmedDown
                .Where(pigTracker, static (_, pigTracker) => !pigTracker.AnyPigs),
            pigTracker.PigsLeft
                .Where(activityTracker, static (_, activityTracker) =>
                    !activityTracker.IsActive.CurrentValue));

        Observable<Unit> failedSource = birdTracker.BirdsLeft
            .Where(pigTracker, static (_, pigTracker) => pigTracker.AnyPigs);

        Observable<bool> result = Observable.Merge(
                clearedSource.Select(static _ => true),
                failedSource.Select(static _ => false))
            .Take(1)
            .Share();

        MovedToNext = Observable.Merge(
            startCameraSwitch.Completed,
            activityTracker.CalmedDown
                .Where(pigTracker_ => pigTracker.AnyPigs && birdTracker.AnyUnlaunchedBirds))
            .TakeUntil(result)
            .Share();

        Cleared = result
            .Where(static isCleared => isCleared)
            .AsUnitObservable();

        Failed = result
            .Where(static isCleared => !isCleared)
            .AsUnitObservable();

        Completed = result.AsUnitObservable();
    }

    public Observable<Unit> Started => _started;
    public Observable<Unit> MovedToNext { get; }
    public Observable<Unit> Cleared { get; }
    public Observable<Unit> Failed { get; }
    public Observable<Unit> Completed { get; }

    public void PostStart() => _started.OnNext(Unit.Default);

    public void Dispose() => _started.Dispose();
}
