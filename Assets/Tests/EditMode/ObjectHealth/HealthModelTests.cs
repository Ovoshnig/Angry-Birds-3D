using NUnit.Framework;
using Ovoshnig.ObjectHealth.Health;
using System;
using UnityEngine;

namespace Ovoshnig.Tests.EditMode.ObjectHealth;

[TestFixture]
public class HealthModelTests
{
    private HealthModel _healthModel;

    [SetUp]
    public void Setup() => _healthModel = new HealthModel(1000f);

    [TestCase(2f)]
    [TestCase(50f)]
    [TestCase(3000f)]
    public void ApplyDamage_PositiveAmount_ReducesHealth(float positiveAmount)
    {
        float initialHealth = _healthModel.Health;

        _healthModel.ApplyDamage(positiveAmount);

        float expectedHealth = Mathf.Max(0f, initialHealth - positiveAmount);
        Assert.That(_healthModel.Health, Is.EqualTo(expectedHealth));
    }

    [Test]
    public void ApplyDamage_ZeroAmount_HealthDoesntChange()
    {
        float initialHealth = _healthModel.Health;

        _healthModel.ApplyDamage(0f);

        Assert.That(_healthModel.Health, Is.EqualTo(initialHealth));
    }

    [TestCase(-2f)]
    [TestCase(-50f)]
    [TestCase(-3000f)]
    public void ApplyDamage_NegativeAmount_ThrowsArgumentException(float negativeAmount) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => _healthModel.ApplyDamage(negativeAmount));
}
