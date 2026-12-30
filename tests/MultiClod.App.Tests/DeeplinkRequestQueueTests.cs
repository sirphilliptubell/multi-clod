using MultiClod.App.Deeplink;
using TUnit.Assertions;
using TUnit.Assertions.Extensions;
using TUnit.Core;

namespace MultiClod.App.Tests;

public sealed class DeeplinkRequestQueueTests
{
    private static readonly DeeplinkSource A = DeeplinkSource.TryParse("https://a.test/s.zip")!;
    private static readonly DeeplinkSource B = DeeplinkSource.TryParse("https://b.test/s.zip")!;
    private static readonly TimeSpan Limit = TimeSpan.FromSeconds(10);

    private readonly HashSet<TrustedServer> trusted = new();
    private readonly List<Prompt> prompts = new();
    private readonly SemaphoreSlim promptShown = new(0);
    private readonly List<string> imported = new();

    [Test]
    public async Task Accepted_Imports_Declined_DoesNot()
    {
        var queue = this.CreateQueue();
        var first = this.RunAsync(queue, A);
        (await this.NextPromptAsync()).Answer.SetResult(true);
        await first.WaitAsync(Limit);
        var second = this.RunAsync(queue, B);
        (await this.NextPromptAsync()).Answer.SetResult(false);
        await second.WaitAsync(Limit);

        await Assert.That(string.Join(",", this.imported)).IsEqualTo(A.Address);
    }

    [Test]
    public async Task Trusted_ImportsWithoutPrompt()
    {
        this.trusted.Add(A.Server!);

        await this.RunAsync(this.CreateQueue(), A).WaitAsync(Limit);

        await Assert.That(this.imported).Count().IsEqualTo(1);
        await Assert.That(this.prompts).IsEmpty();
    }

    [Test]
    public async Task Repeat_IsDroppedWhilePendingAndWhileImporting()
    {
        var queue = this.CreateQueue();
        var finishImport = new TaskCompletionSource();
        var started = new TaskCompletionSource();
        var first = queue.RunAsync(A, async _ =>
        {
            started.SetResult();
            await finishImport.Task;
        });
        var prompt = await this.NextPromptAsync();

        await this.RunAsync(queue, A).WaitAsync(Limit);
        prompt.Answer.SetResult(true);
        await started.Task.WaitAsync(Limit);
        await this.RunAsync(queue, A).WaitAsync(Limit);
        finishImport.SetResult();
        await first.WaitAsync(Limit);

        await Assert.That(this.imported).IsEmpty();
        await Assert.That(this.prompts).Count().IsEqualTo(1);
    }

    [Test]
    public async Task FailedImport_CanBeOpenedAgain()
    {
        this.trusted.Add(A.Server!);
        var queue = this.CreateQueue();

        await Assert.That(async () => await queue.RunAsync(A, _ => throw new InvalidOperationException()))
            .Throws<InvalidOperationException>();
        await this.RunAsync(queue, A).WaitAsync(Limit);

        await Assert.That(this.imported).Count().IsEqualTo(1);
    }

    [Test]
    public async Task Prompts_AreShownOneAtATimeInOrder()
    {
        var queue = this.CreateQueue();
        var c = DeeplinkSource.TryParse(@"C:\logs\s.zip")!;
        var all = Task.WhenAll(this.RunAsync(queue, A), this.RunAsync(queue, B), this.RunAsync(queue, c));

        foreach (var expected in new[] { A, B, c })
        {
            var prompt = await this.NextPromptAsync();
            await Assert.That(prompt.Source).IsSameReferenceAs(expected);
            await Assert.That(this.prompts.Count(p => !p.Answer.Task.IsCompleted)).IsEqualTo(1);
            prompt.Answer.SetResult(true);
        }

        await all.WaitAsync(Limit);
    }

    [Test]
    public async Task WaitingLink_SkipsPromptOnceItsServerBecomesTrusted()
    {
        var queue = this.CreateQueue();
        var other = DeeplinkSource.TryParse("https://a.test/other.zip")!;
        var all = Task.WhenAll(this.RunAsync(queue, A), this.RunAsync(queue, other));

        var prompt = await this.NextPromptAsync();
        this.trusted.Add(A.Server!);
        prompt.Answer.SetResult(true);
        await all.WaitAsync(Limit);

        await Assert.That(this.imported).Count().IsEqualTo(2);
        await Assert.That(this.prompts).Count().IsEqualTo(1);
    }

    [Test]
    public async Task Redirect_IsCheckedAgainstTrustAndNamesItsOrigin()
    {
        this.trusted.Add(A.Server!);
        var queue = this.CreateQueue();
        var approved = false;
        var run = queue.RunAsync(A, async approveRedirect => approved = await approveRedirect(B));

        var prompt = await this.NextPromptAsync();
        prompt.Answer.SetResult(true);
        await run.WaitAsync(Limit);

        await Assert.That(prompt.Source).IsSameReferenceAs(B);
        await Assert.That(prompt.RedirectedFrom).IsSameReferenceAs(A);
        await Assert.That(approved).IsTrue();
    }

    private DeeplinkRequestQueue CreateQueue() => new(
        server => server is not null && this.trusted.Contains(server),
        (source, redirectedFrom) =>
        {
            var prompt = new Prompt(source, redirectedFrom, new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously));
            this.prompts.Add(prompt);
            this.promptShown.Release();
            return prompt.Answer.Task;
        });

    private Task RunAsync(DeeplinkRequestQueue queue, DeeplinkSource source) => queue.RunAsync(source, _ =>
    {
        lock (this.imported)
        {
            this.imported.Add(source.Address);
        }

        return Task.CompletedTask;
    });

    private async Task<Prompt> NextPromptAsync()
    {
        await Assert.That(await this.promptShown.WaitAsync(Limit)).IsTrue();
        return this.prompts[^1];
    }

    private sealed record Prompt(DeeplinkSource Source, DeeplinkSource? RedirectedFrom, TaskCompletionSource<bool> Answer);
}
