using NUnit.Framework;
using Ovoshnig.Audio.Music.Queue;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Ovoshnig.Tests.EditMode.Audio.Music;

public sealed class MusicQueueTests
{
    private MusicQueue<object> _queue;

    [SetUp]
    public void SetUp() => _queue = new MusicQueue<object>();

    [Test]
    public void Clear_OnNewQueue_DoesNotThrow_AndQueueRemainsEmpty()
    {
        Assert.DoesNotThrow(_queue.Clear);
        Assert.That(_queue.TryGetNextClipKey(out _), Is.False);
    }

    [Test]
    public void SetClipKeys_Null_Throws() =>
        Assert.Throws<ArgumentNullException>(() => _queue.SetClipKeys(null));

    [Test]
    public void SetClipKeys_EmptySequence_MakesQueueEmpty()
    {
        _queue.SetClipKeys([]);

        Assert.That(_queue.TryGetNextClipKey(out _), Is.False);
    }

    [Test]
    public void TryGetNextClipKey_WhenEmpty_ReturnsFalse_AndOutputsNull()
    {
        bool ok = _queue.TryGetNextClipKey(out object key);

        Assert.That(ok, Is.False);
        Assert.That(key, Is.Null);
    }

    [Test]
    public void TryGetNextClipKey_AfterSetClipKeys_ReturnsItemsInOriginalOrder()
    {
        object a = new();
        object b = new();
        object c = new();

        _queue.SetClipKeys([a, b, c]);

        Assert.That(_queue.TryGetNextClipKey(out object k1), Is.True);
        Assert.That(k1, Is.SameAs(a));
        Assert.That(_queue.TryGetNextClipKey(out object k2), Is.True);
        Assert.That(k2, Is.SameAs(b));
        Assert.That(_queue.TryGetNextClipKey(out object k3), Is.True);
        Assert.That(k3, Is.SameAs(c));
        Assert.That(_queue.TryGetNextClipKey(out _), Is.False);
    }

    [Test]
    public void Clear_AfterSetClipKeys_EmptiesQueue()
    {
        _queue.SetClipKeys([new(), new()]);

        _queue.Clear();

        Assert.That(_queue.TryGetNextClipKey(out _), Is.False);
    }

    [Test]
    public void ShuffleClipKeys_WhenEmpty_DoesNotThrow_AndRemainsEmpty()
    {
        Assert.DoesNotThrow(_queue.ShuffleClipKeys);
        Assert.That(_queue.TryGetNextClipKey(out _), Is.False);
    }

    [Test]
    public void ShuffleClipKeys_WhenSingleElement_PreservesThatElement()
    {
        object only = new();
        _queue.SetClipKeys([only]);

        _queue.ShuffleClipKeys();

        Assert.That(_queue.TryGetNextClipKey(out object key), Is.True);
        Assert.That(key, Is.SameAs(only));
        Assert.That(_queue.TryGetNextClipKey(out _), Is.False);
    }

    [Test]
    public void ShuffleClipKeys_PreservesAllElements_AndCount_ForUniqueElements()
    {
        object[] items = [.. Enumerable.Range(0, 50).Select(static _ => new object())];
        _queue.SetClipKeys(items);

        _queue.ShuffleClipKeys();

        object[] dequeued = [.. DequeueAll(_queue)];

        Assert.That(dequeued, Has.Length.EqualTo(items.Length));
        CollectionAssert.AreEquivalent(items, dequeued);
    }

    [Test]
    public void ShuffleClipKeys_PreservesDuplicates_MultisetEquality()
    {
        object shared = new();
        object[] items = [shared, new(), shared, shared, new(), shared];
        _queue.SetClipKeys(items);

        _queue.ShuffleClipKeys();

        object[] dequeued = [.. DequeueAll(_queue)];

        Assert.That(dequeued, Has.Length.EqualTo(items.Length));
        AssertMultisetEqualByReference(items, dequeued);
    }

    [Test]
    public void ShuffleClipKeys_DoesNotLoseElements_AfterMultipleShuffles()
    {
        object[] items = [.. Enumerable.Range(0, 30).Select(static _ => new object())];
        _queue.SetClipKeys(items);

        for (int i = 0; i < 10; i++)
            _queue.ShuffleClipKeys();

        object[] dequeued = [.. DequeueAll(_queue)];
        Assert.That(dequeued, Has.Length.EqualTo(items.Length));
        CollectionAssert.AreEquivalent(items, dequeued);
    }

    private static IEnumerable<object> DequeueAll(MusicQueue<object> queue)
    {
        while (queue.TryGetNextClipKey(out object key))
            yield return key;
    }

    private static void AssertMultisetEqualByReference(IReadOnlyList<object> expected,
        IReadOnlyList<object> actual)
    {
        Dictionary<object, int> expectedCounts = CountByRef(expected);
        Dictionary<object, int> actualCounts = CountByRef(actual);

        Assert.That(actualCounts, Has.Count.EqualTo(expectedCounts.Count));

        foreach (KeyValuePair<object, int> kvp in expectedCounts)
        {
            Assert.That(actualCounts.TryGetValue(kvp.Key, out int actualCount), Is.True);
            Assert.That(actualCount, Is.EqualTo(kvp.Value));
        }
    }

    private static Dictionary<object, int> CountByRef(IEnumerable<object> sequence)
    {
        Dictionary<object, int> dictionary = new(ReferenceEqualityComparer.Instance);

        foreach (object obj in sequence)
        {
            dictionary.TryGetValue(obj, out int count);
            dictionary[obj] = count + 1;
        }

        return dictionary;
    }
}
