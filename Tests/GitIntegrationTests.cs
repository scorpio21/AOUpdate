using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using AOUpdate.Core;
using Xunit;

namespace AOUpdate.Tests;

/// <summary>
/// Tests de integración contra Git real. Todos los repositorios y remotos son
/// locales y se crean bajo la carpeta temporal de cada test.
/// </summary>
public sealed class GitIntegrationTests
{
    [Fact]
    public void Commit_WithStagedFile_Succeeds()
    {
        using var sandbox = new LocalGitSandbox();
        string repo = sandbox.CreateRepository();
        File.WriteAllText(Path.Combine(repo, "uno.txt"), "contenido");

        AssertSuccess(sandbox.Run(repo, "add", "uno.txt"));
        AssertSuccess(sandbox.Run(repo, "commit", "-m", "test: primer commit"));
        Assert.Equal("test: primer commit", sandbox.Run(repo, "log", "-1", "--pretty=%s").Output.Trim());
    }

    [Fact]
    public void Commit_WithoutChanges_FailsWithoutChangingHistory()
    {
        using var sandbox = new LocalGitSandbox();
        string repo = sandbox.CreateRepository();
        sandbox.MakeInitialCommit(repo);
        string original = sandbox.Run(repo, "rev-parse", "HEAD").Output.Trim();

        var result = sandbox.Run(repo, "commit", "-m", "no debe crearse");

        Assert.NotEqual(0, result.ExitCode);
        Assert.Equal(original, sandbox.Run(repo, "rev-parse", "HEAD").Output.Trim());
    }

    [Fact]
    public void Push_ToLocalBareRemote_Succeeds()
    {
        using var sandbox = new LocalGitSandbox();
        string repo = sandbox.CreateRepository();
        sandbox.MakeInitialCommit(repo);
        string remote = sandbox.CreateBareRemote();
        AssertSuccess(sandbox.Run(repo, "remote", "add", "origin", remote));

        AssertSuccess(sandbox.Run(repo, "push", "-u", "origin", "main"));
        string localSha = sandbox.Run(repo, "rev-parse", "HEAD").Output.Trim();
        string remoteSha = sandbox.Run(remote, "rev-parse", "refs/heads/main").Output.Trim();
        Assert.Equal(localSha, remoteSha);
    }

    [Fact]
    public void Push_WithoutRemote_ReturnsError()
    {
        using var sandbox = new LocalGitSandbox();
        string repo = sandbox.CreateRepository();
        sandbox.MakeInitialCommit(repo);

        var result = sandbox.Run(repo, "push", "origin", "main");

        Assert.NotEqual(0, result.ExitCode);
    }

    [Fact]
    public void Status_DetectsTrackedAndUntrackedChanges()
    {
        using var sandbox = new LocalGitSandbox();
        string repo = sandbox.CreateRepository();
        sandbox.MakeInitialCommit(repo);
        Assert.False(GitOutputParser.HasLocalChanges(sandbox.Run(repo, "status", "--porcelain").Output));

        File.AppendAllText(Path.Combine(repo, "inicio.txt"), "modificado");
        File.WriteAllText(Path.Combine(repo, "nuevo.txt"), "sin seguimiento");
        var result = sandbox.Run(repo, "status", "--porcelain");

        AssertSuccess(result);
        Assert.True(GitOutputParser.HasLocalChanges(result.Output));
        Assert.Contains("inicio.txt", result.Output);
        Assert.Contains("nuevo.txt", result.Output);
    }

    [Fact]
    public void RevList_CountsLocalAheadCorrectly()
    {
        using var sandbox = new LocalGitSandbox();
        string repo = sandbox.CreateRepository();
        sandbox.MakeInitialCommit(repo);
        string remote = sandbox.CreateBareRemote();
        AssertSuccess(sandbox.Run(repo, "remote", "add", "origin", remote));
        AssertSuccess(sandbox.Run(repo, "push", "-u", "origin", "main"));
        File.WriteAllText(Path.Combine(repo, "segundo.txt"), "nuevo commit");
        AssertSuccess(sandbox.Run(repo, "add", "segundo.txt"));
        AssertSuccess(sandbox.Run(repo, "commit", "-m", "segundo"));

        var result = sandbox.Run(repo, "rev-list", "--left-right", "--count", "origin/main...main");

        AssertSuccess(result);
        Assert.True(GitOutputParser.TryParseDivergence(result.Output, out int behind, out int ahead));
        Assert.Equal(0, behind);
        Assert.Equal(1, ahead);
    }

    [Fact]
    public void Stash_PushAndApply_RecoversTrackedChangesWithoutDropping()
    {
        using var sandbox = new LocalGitSandbox();
        string repo = sandbox.CreateRepository();
        sandbox.MakeInitialCommit(repo);
        File.AppendAllText(Path.Combine(repo, "inicio.txt"), "\nmodificado");
        AssertSuccess(sandbox.Run(repo, "stash", "push", "-m", "test stash"));
        Assert.False(GitOutputParser.HasLocalChanges(sandbox.Run(repo, "status", "--porcelain").Output));
        var items = GitStashParser.Parse(sandbox.Run(repo, "stash", "list", "--format=%gd%x09%gs").Output);
        var stash = Assert.Single(items);
        Assert.Equal("stash@{0}", stash.Reference);
        AssertSuccess(sandbox.Run(repo, "stash", "apply", stash.Reference));
        Assert.True(GitOutputParser.HasLocalChanges(sandbox.Run(repo, "status", "--porcelain").Output));
        Assert.Single(GitStashParser.Parse(sandbox.Run(repo, "stash", "list", "--format=%gd%x09%gs").Output));
    }

    [Fact]
    public void Stash_PushUntrackedAndPop_RecoversNewFilesAndRemovesStash()
    {
        using var sandbox = new LocalGitSandbox();
        string repo = sandbox.CreateRepository();
        sandbox.MakeInitialCommit(repo);
        string nuevo = Path.Combine(repo, "nuevo-stash.txt");
        File.WriteAllText(nuevo, "no seguido");
        AssertSuccess(sandbox.Run(repo, "stash", "push", "--include-untracked", "-m", "test no seguidos"));
        Assert.False(File.Exists(nuevo));
        AssertSuccess(sandbox.Run(repo, "stash", "pop", "stash@{0}"));
        Assert.True(File.Exists(nuevo));
        Assert.Empty(GitStashParser.Parse(sandbox.Run(repo, "stash", "list", "--format=%gd%x09%gs").Output));
    }

    [Fact]
    public async System.Threading.Tasks.Task AddSelected_LargeSelection_ExcludesUncheckedFile()
    {
        using var sandbox = new LocalGitSandbox();
        string repo = sandbox.CreateRepository();
        sandbox.MakeInitialCommit(repo);
        var paths = new string[1246];
        for (int i = 0; i < paths.Length; i++)
        {
            paths[i] = $"archivo con nombre largo para probar el limite de Windows {i:D4}.txt";
            File.WriteAllText(Path.Combine(repo, paths[i]), "contenido");
        }
        File.WriteAllText(Path.Combine(repo, "no seleccionado.txt"), "excluir");
        AssertSuccess(sandbox.Run(repo, "add", "no seleccionado.txt"));
        AssertSuccess(sandbox.Run(repo, "reset", "--mixed", "-q"));
        Assert.True(string.Join(" ", paths).Length > 32767);
        var result = await GitProcessRunner.AddSelectedAsync(repo, System.Threading.CancellationToken.None, paths);
        Assert.True(result.ExitCode == 0, result.Error);
        var staged = sandbox.Run(repo, "diff", "--cached", "--name-only", "-z");
        AssertSuccess(staged);
        Assert.Equal(paths.OrderBy(x => x, StringComparer.Ordinal),
            staged.Output.Split('\0', StringSplitOptions.RemoveEmptyEntries).OrderBy(x => x, StringComparer.Ordinal));
    }

    [Fact]
    public async System.Threading.Tasks.Task AddSelected_LiteralUnicodeAndDeletion()
    {
        using var sandbox = new LocalGitSandbox();
        string repo = sandbox.CreateRepository();
        sandbox.MakeInitialCommit(repo);
        File.Delete(Path.Combine(repo, "inicio.txt"));
        File.WriteAllText(Path.Combine(repo, "dato[1] español.txt"), "seleccionar");
        File.WriteAllText(Path.Combine(repo, "dato1 español.txt"), "excluir");
        var result = await GitProcessRunner.AddSelectedAsync(repo, System.Threading.CancellationToken.None,
            new[] { "inicio.txt", "dato[1] español.txt" });
        Assert.True(result.ExitCode == 0, result.Error);
        var staged = sandbox.Run(repo, "diff", "--cached", "--name-only", "-z");
        AssertSuccess(staged);
        Assert.Equal(new[] { "dato[1] español.txt", "inicio.txt" }, staged.Output.Split('\0', StringSplitOptions.RemoveEmptyEntries));
    }

    [Fact]
    public async System.Threading.Tasks.Task AddSelected_PreCanceled_DoesNotStage()
    {
        using var sandbox = new LocalGitSandbox();
        string repo = sandbox.CreateRepository();
        sandbox.MakeInitialCommit(repo);
        File.WriteAllText(Path.Combine(repo, "nuevo.txt"), "contenido");
        using var cts = new System.Threading.CancellationTokenSource();
        cts.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => GitProcessRunner.AddSelectedAsync(repo, cts.Token, new[] { "nuevo.txt" }));
        Assert.Empty(sandbox.Run(repo, "diff", "--cached", "--name-only").Output.Trim());
    }

    [Fact]
    public async System.Threading.Tasks.Task AddSelected_EmptySelectionRejected()
    {
        await Assert.ThrowsAsync<ArgumentException>(() => GitProcessRunner.AddSelectedAsync(Environment.CurrentDirectory,
            System.Threading.CancellationToken.None, Array.Empty<string>()));
    }

    private static void AssertSuccess(GitResult result) =>
        Assert.True(result.ExitCode == 0,
            $"git devolvió {result.ExitCode}. stdout: {result.Output}; stderr: {result.Error}");

    private readonly record struct GitResult(int ExitCode, string Output, string Error);

    private sealed class LocalGitSandbox : IDisposable
    {
        private readonly string root = Path.Combine(Path.GetTempPath(), "AOUpdate.Tests", Guid.NewGuid().ToString("N"));
        private int count;

        public LocalGitSandbox() => Directory.CreateDirectory(root);

        public string CreateRepository()
        {
            string path = Path.Combine(root, "repo" + ++count);
            Directory.CreateDirectory(path);
            AssertSuccess(Run(path, "init", "-b", "main"));
            AssertSuccess(Run(path, "config", "user.name", "AOUpdate Tests"));
            AssertSuccess(Run(path, "config", "user.email", "tests@example.invalid"));
            return path;
        }

        public string CreateBareRemote()
        {
            string path = Path.Combine(root, "remote" + ++count + ".git");
            Directory.CreateDirectory(path);
            AssertSuccess(Run(path, "init", "--bare"));
            return path;
        }

        public void MakeInitialCommit(string repo)
        {
            File.WriteAllText(Path.Combine(repo, "inicio.txt"), "inicio");
            AssertSuccess(Run(repo, "add", "inicio.txt"));
            AssertSuccess(Run(repo, "commit", "-m", "inicio"));
        }

        public GitResult Run(string directory, params string[] arguments)
        {
            using var p = new Process();
            p.StartInfo = new ProcessStartInfo("git")
            {
                WorkingDirectory = directory,
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                StandardOutputEncoding = Encoding.UTF8,
                StandardErrorEncoding = Encoding.UTF8
            };
            p.StartInfo.Environment["GIT_TERMINAL_PROMPT"] = "0";
            p.StartInfo.Environment["GIT_CONFIG_NOSYSTEM"] = "1";
            p.StartInfo.Environment["GIT_CONFIG_GLOBAL"] = Path.Combine(root, "sin-config-global");
            foreach (string argument in arguments) p.StartInfo.ArgumentList.Add(argument);
            if (!p.Start()) throw new InvalidOperationException("No se pudo iniciar Git.");
            var stdout = p.StandardOutput.ReadToEndAsync();
            var stderr = p.StandardError.ReadToEndAsync();
            if (!p.WaitForExit(20000))
            {
                p.Kill(entireProcessTree: true);
                throw new TimeoutException("Git superó el límite de 20 segundos.");
            }
            return new GitResult(p.ExitCode, stdout.GetAwaiter().GetResult(), stderr.GetAwaiter().GetResult());
        }

        public void Dispose()
        {
            try { Directory.Delete(root, recursive: true); }
            catch (IOException) { /* archivos temporalmente ocupados por antivirus */ }
            catch (UnauthorizedAccessException) { /* limpieza temporal en Windows */ }
        }
    }
}
