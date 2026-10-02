using MultiClod.App.Activation;
using TUnit.Assertions;
using TUnit.Assertions.Extensions;
using TUnit.Core;

namespace MultiClod.App.Tests;

public sealed class UrlLinkGateTests
{
    [Test]
    public async Task Offer_WhenIdle_RunsImmediately()
    {
        var handled = new List<string>();
        var gate = new UrlLinkGate(() => true, url =>
        {
            handled.Add(url);
            return Task.CompletedTask;
        });

        gate.Offer("a");

        await Assert.That(handled).IsEquivalentTo(new[] { "a" });
    }

    [Test]
    public async Task Offer_WhileModalOpen_HoldsUntilDrain()
    {
        var modalOpen = true;
        var handled = new List<string>();
        var gate = new UrlLinkGate(() => !modalOpen, url =>
        {
            handled.Add(url);
            return Task.CompletedTask;
        });

        gate.Offer("a");
        await Assert.That(handled).IsEmpty();

        modalOpen = false;
        gate.Drain();

        await Assert.That(handled).IsEquivalentTo(new[] { "a" });
    }

    [Test]
    public async Task Drain_RunsQueuedLinksOneAtATimeInOrder()
    {
        var modalOpen = true;
        var handled = new List<string>();
        var running = new List<TaskCompletionSource>();
        var gate = new UrlLinkGate(() => !modalOpen, url =>
        {
            handled.Add(url);
            var tcs = new TaskCompletionSource();
            running.Add(tcs);
            return tcs.Task;
        });

        gate.Offer("a");
        gate.Offer("b");
        modalOpen = false;
        gate.Drain();

        // "a" is still in flight, so "b" must wait even though no modal is open.
        await Assert.That(handled).IsEquivalentTo(new[] { "a" });

        running[0].SetResult();
        await Assert.That(handled).IsEquivalentTo(new[] { "a", "b" });
    }

    [Test]
    public async Task ThrowingHandler_DoesNotWedgeLaterLinks()
    {
        var handled = new List<string>();
        var failures = new List<Exception>();
        var gate = new UrlLinkGate(
            () => true,
            url =>
            {
                handled.Add(url);
                if (url == "bad")
                {
                    throw new InvalidOperationException("boom");
                }

                return Task.CompletedTask;
            },
            failures.Add);

        gate.Offer("bad");
        gate.Offer("good");

        await Assert.That(handled).IsEquivalentTo(new[] { "bad", "good" });
        await Assert.That(failures).Count().IsEqualTo(1);
    }

    [Test]
    public async Task AsyncFailingHandler_DoesNotWedgeLaterLinks()
    {
        var handled = new List<string>();
        var gate = new UrlLinkGate(
            () => true,
            async url =>
            {
                handled.Add(url);
                await Task.Yield();
                if (url == "bad")
                {
                    throw new InvalidOperationException("boom");
                }
            });

        gate.Offer("bad");
        gate.Offer("good");

        // Handlers hop threads at Task.Yield, so give the chain a moment to finish.
        var deadline = DateTime.UtcNow.AddSeconds(5);
        while (handled.Count < 2 && DateTime.UtcNow < deadline)
        {
            await Task.Delay(10);
        }

        await Assert.That(handled).IsEquivalentTo(new[] { "bad", "good" });
    }
}
