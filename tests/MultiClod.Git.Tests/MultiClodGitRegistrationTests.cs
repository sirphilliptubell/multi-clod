using Microsoft.Extensions.DependencyInjection;
using MultiClod.Git;
using TUnit.Assertions;
using TUnit.Assertions.Extensions;
using TUnit.Core;

namespace MultiClod.Git.Tests;

public sealed class MultiClodGitRegistrationTests
{
    // Reflection-driven so a command or operation added later without a registration fails here.
    private static IEnumerable<Type> PublicServiceInterfaces() =>
        typeof(ICliRunner).Assembly.GetExportedTypes()
            .Where(t => t.IsInterface);

    [Test]
    public async Task AddMultiClodGit_ResolvesEveryPublicInterface()
    {
        var services = new ServiceCollection().AddMultiClodGit();
        using var provider = services.BuildServiceProvider(new ServiceProviderOptions { ValidateOnBuild = true, ValidateScopes = true });

        var unresolved = PublicServiceInterfaces()
            .Where(type => provider.GetService(type) is null)
            .Select(type => type.FullName)
            .ToList();

        await Assert.That(unresolved).IsEmpty();
    }

    [Test]
    public async Task AddMultiClodGit_PublicInterfaceSetIsNotEmpty()
    {
        // Guards the guard: the reflection above must actually be finding the library's interfaces.
        await Assert.That(PublicServiceInterfaces().Count()).IsGreaterThan(15);
    }

    [Test]
    public async Task AddMultiClodGit_AppliedTwice_RegistersEachServiceOnce()
    {
        var once = new ServiceCollection().AddMultiClodGit();
        var twice = new ServiceCollection().AddMultiClodGit().AddMultiClodGit();

        await Assert.That(twice.Count).IsEqualTo(once.Count);
    }

    [Test]
    public async Task AddMultiClodGit_ResolvesSingletons()
    {
        using var provider = new ServiceCollection().AddMultiClodGit().BuildServiceProvider();

        await Assert.That(provider.GetRequiredService<ICliRunner>()).IsSameReferenceAs(provider.GetRequiredService<ICliRunner>());
    }
}
