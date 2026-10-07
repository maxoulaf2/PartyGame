using System.Diagnostics;
using PartyGame.Tests.Shared;

namespace PartyGame.Server.Tests.Deployment;

public sealed class InstallScriptTests
{
    [Theory]
    [InlineData("install.sh")]
    [InlineData("kiosk.sh")]
    public async Task PiScript_Shellcheck_FindsNothing(string script)
    {
        var shellcheck = (Environment.GetEnvironmentVariable("PATH") ?? string.Empty)
            .Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries)
            .SelectMany(directory => new[] { Path.Combine(directory, "shellcheck"), Path.Combine(directory, "shellcheck.exe") })
            .FirstOrDefault(File.Exists);
        Assert.SkipWhen(shellcheck is null, "shellcheck is not installed");

        var startInfo = new ProcessStartInfo(shellcheck!) { RedirectStandardOutput = true, RedirectStandardError = true };
        startInfo.ArgumentList.Add(Path.Combine(RepositoryRoot.Find(), "scripts", "pi", script));
        using var process = Process.Start(startInfo)!;
        var output = await process.StandardOutput.ReadToEndAsync(TestContext.Current.CancellationToken);
        await process.WaitForExitAsync(TestContext.Current.CancellationToken);

        Assert.True(process.ExitCode == 0, output);
    }
}
