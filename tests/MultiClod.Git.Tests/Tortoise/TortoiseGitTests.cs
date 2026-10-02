using Moq;
using MultiClod.Git.Tortoise;
using TUnit.Assertions;
using TUnit.Assertions.Extensions;
using TUnit.Core;

namespace MultiClod.Git.Tests.Tortoise;

public sealed class TortoiseGitTests
{
    private readonly Mock<ITortoiseGitLocator> locator = new();
    private readonly Mock<IShellLauncher> launcher = new();

    private TortoiseGitDiff Create() => new(this.locator.Object, this.launcher.Object);

    [Test]
    public async Task Diff_Installed_LaunchesRecordedExecutableWithQuotedPath()
    {
        this.locator.Setup(l => l.TryGetProcPathAsync(It.IsAny<CancellationToken>())).ReturnsAsync("C:\\Program Files\\TortoiseGit\\bin\\TortoiseGitProc.exe");

        await this.Create().DiffAsync("C:\\my repo\\sub", null, CancellationToken.None);

        this.launcher.Verify(l => l.Launch("C:\\Program Files\\TortoiseGit\\bin\\TortoiseGitProc.exe", "/command:diff /path:\"C:\\my repo\\sub\""), Times.Once);
    }

    [Test]
    public async Task Diff_NotInstalled_LaunchesNothingAndDoesNotThrow()
    {
        this.locator.Setup(l => l.TryGetProcPathAsync(It.IsAny<CancellationToken>())).ReturnsAsync((string?)null);

        await this.Create().DiffAsync("C:\\repo", null, CancellationToken.None);

        this.launcher.VerifyNoOtherCalls();
    }

    [Test]
    public async Task Diff_CancelledBeforeLaunch_ThrowsAndLaunchesNothing()
    {
        this.locator.Setup(l => l.TryGetProcPathAsync(It.IsAny<CancellationToken>())).ReturnsAsync("C:\\tg.exe");
        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();

        await Assert.That(async () => await this.Create().DiffAsync("C:\\repo", null, cts.Token)).Throws<OperationCanceledException>();

        this.launcher.VerifyNoOtherCalls();
    }

    [Test]
    public async Task Diff_InvokesConfigureCallback()
    {
        this.locator.Setup(l => l.TryGetProcPathAsync(It.IsAny<CancellationToken>())).ReturnsAsync((string?)null);
        var invoked = false;

        await this.Create().DiffAsync("C:\\repo", _ => invoked = true, CancellationToken.None);

        await Assert.That(invoked).IsTrue();
    }

    [Test]
    public async Task Locator_Cancelled_Throws()
    {
        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();

        await Assert.That(async () => await new TortoiseGitLocator().TryGetProcPathAsync(cts.Token)).Throws<OperationCanceledException>();
    }

    [Test]
    public async Task Locator_Registry_ReadNeverThrows()
    {
        // The registry read itself is intentionally thin and not unit tested against HKLM; this only
        // proves an absent or unreadable key surfaces as "not installed" instead of an exception.
        var locator = new TortoiseGitLocator();

        var procPath = await locator.TryGetProcPathAsync(CancellationToken.None);

        await Assert.That(await locator.IsInstalledAsync(CancellationToken.None)).IsEqualTo(procPath is not null);
    }
}
