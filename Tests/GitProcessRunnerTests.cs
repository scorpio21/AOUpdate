using AOUpdate.Core;
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace AOUpdate.Tests;

public class GitProcessRunnerTests
{
    [Fact]
    public async Task PreCanceledToken_DoesNotStartGit()
    {
        using var cts = new CancellationTokenSource();
        cts.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => GitProcessRunner.RunAsync(Environment.CurrentDirectory, cts.Token, "--version"));
    }

    [Fact]
    public async Task Version_CompletesNormally()
    {
        var result = await GitProcessRunner.RunAsync(Environment.CurrentDirectory,
            CancellationToken.None, "--version");
        Assert.Equal(0, result.ExitCode);
        Assert.Contains("git version", result.Output);
    }
}
