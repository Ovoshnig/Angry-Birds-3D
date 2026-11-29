using NUnit.Framework;
using Ovoshnig.GameSettings;
using Ovoshnig.ObjectCollision.Collision;
using UnityEngine;

namespace Ovoshnig.Tests.EditMode.ObjectCollision;

[TestFixture]
public class CollisionEvaluatorTests
{
    private const float GlidingThreshold = 0.5f;
    private const float CollisionThreshold = 10f;
    private const float DamageThreshold = 100f;

    private CollisionEvaluator _evaluator;

    [SetUp]
    public void SetUp()
    {
        CollisionSettings settings = new(GlidingThreshold, CollisionThreshold, DamageThreshold);
        _evaluator = new CollisionEvaluator(settings);
    }

    [Test]
    public void TryEvaluate_NoContacts_ReturnsFalse_AndZeroImpactForce()
    {
        CollisionRawData rawData = CreateCollisionRawData(contactCount: 0, impulseMagnitude: 50f);

        bool result = _evaluator.TryEvaluate(in rawData, out CollisionType type, out float impactForce);

        Assert.That(result, Is.False);
        Assert.That(type, Is.EqualTo(CollisionType.Collision));
        Assert.That(impactForce, Is.EqualTo(0f));
    }

    [Test]
    public void TryEvaluate_ImpactForceAtDamageThreshold_ReturnsDamage()
    {
        CollisionRawData rawData = CreateCollisionRawData(impulseMagnitude: DamageThreshold);

        bool result = _evaluator.TryEvaluate(in rawData, out CollisionType type, out float impactForce);

        Assert.That(result, Is.True);
        Assert.That(type, Is.EqualTo(CollisionType.Damage));
        Assert.That(impactForce, Is.EqualTo(DamageThreshold).Within(1e-4f));
    }

    [Test]
    public void TryEvaluate_ImpactForceAboveDamageThreshold_ReturnsDamage()
    {
        CollisionRawData rawData = CreateCollisionRawData(impulseMagnitude: DamageThreshold + 50f);

        bool result = _evaluator.TryEvaluate(in rawData, out CollisionType type, out _);

        Assert.That(result, Is.True);
        Assert.That(type, Is.EqualTo(CollisionType.Damage));
    }

    [Test]
    public void TryEvaluate_ImpactForceBetweenCollisionAndDamage_ReturnsCollision()
    {
        float impactForce = (CollisionThreshold + DamageThreshold) * 0.5f;
        CollisionRawData rawData = CreateCollisionRawData(impulseMagnitude: impactForce,
            relativeVelocity: Vector3.up);

        bool result = _evaluator.TryEvaluate(in rawData, out CollisionType type,
            out float actualImpactForce);

        Assert.That(result, Is.True);
        Assert.That(type, Is.EqualTo(CollisionType.Collision));
        Assert.That(actualImpactForce, Is.EqualTo(impactForce).Within(1e-4f));
    }

    [Test]
    public void TryEvaluate_ImpactForceAtCollisionThreshold_ReturnsCollision()
    {
        CollisionRawData rawData = CreateCollisionRawData(impulseMagnitude: CollisionThreshold,
            relativeVelocity: Vector3.up);

        bool result = _evaluator.TryEvaluate(in rawData, out CollisionType type, out _);

        Assert.That(result, Is.True);
        Assert.That(type, Is.EqualTo(CollisionType.Collision));
    }

    [Test]
    public void TryEvaluate_BelowCollisionThreshold_GlidingAngle_ReturnsGliding()
    {
        float impulseMagnitude = CollisionThreshold * 0.5f;
        CollisionRawData rawData = CreateCollisionRawData(impulseMagnitude: impulseMagnitude,
            contactNormal: Vector3.up,
            relativeVelocity: Vector3.right);

        bool result = _evaluator.TryEvaluate(in rawData, out CollisionType type, out _);

        Assert.That(result, Is.False);
        Assert.That(type, Is.EqualTo(CollisionType.Collision));
    }

    [Test]
    public void TryEvaluate_AtCollisionThreshold_GlidingAngle_ReturnsGliding()
    {
        CollisionRawData rawData = CreateCollisionRawData(impulseMagnitude: CollisionThreshold,
            contactNormal: Vector3.up,
            relativeVelocity: Vector3.right);

        bool result = _evaluator.TryEvaluate(in rawData, out CollisionType type, out _);

        Assert.That(result, Is.True);
        Assert.That(type, Is.EqualTo(CollisionType.Gliding));
    }

    [Test]
    public void TryEvaluate_BelowCollisionThresholdNotGliding_ReturnsFalse()
    {
        float impulseMagnitude = CollisionThreshold * 0.5f;
        CollisionRawData rawData = CreateCollisionRawData(impulseMagnitude: impulseMagnitude,
            contactNormal: Vector3.up,
            relativeVelocity: Vector3.up);

        bool result = _evaluator.TryEvaluate(in rawData, out CollisionType type,
            out float actualImpactForce);

        Assert.That(result, Is.False);
        Assert.That(type, Is.EqualTo(CollisionType.Collision));
        Assert.That(actualImpactForce, Is.EqualTo(impulseMagnitude).Within(1e-4f));
    }

    [Test]
    public void TryEvaluate_HighImpactForceWithGlidingAngle_ReturnsDamageNotGliding()
    {
        CollisionRawData rawData = CreateCollisionRawData(impulseMagnitude: DamageThreshold + 1f,
            contactNormal: Vector3.up,
            relativeVelocity: Vector3.right);

        bool result = _evaluator.TryEvaluate(in rawData, out CollisionType type, out _);

        Assert.That(result, Is.True);
        Assert.That(type, Is.EqualTo(CollisionType.Damage));
    }

    private static CollisionRawData CreateCollisionRawData(float impulseMagnitude, int contactCount = 1,
        Vector3? contactNormal = null, Vector3? relativeVelocity = null) =>
        new(contactNormal ?? Vector3.up, relativeVelocity ?? Vector3.forward, impulseMagnitude, contactCount);
}
