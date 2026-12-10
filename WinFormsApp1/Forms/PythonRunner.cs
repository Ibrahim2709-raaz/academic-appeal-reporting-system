using System.ComponentModel;
using System.Diagnostics;
using System.Text;

namespace WinFormsApp1;

public static class PythonRunner
{
    // Set APPEAL_PYTHON_PATH to an absolute python.exe path when automatic
    // discovery is not appropriate for a deployment.
    private const string PythonPathEnvironmentVariable = "APPEAL_PYTHON_PATH";
    private const string TimeoutEnvironmentVariable = "APPEAL_PYTHON_TIMEOUT_SECONDS";
    private const int DefaultTimeoutSeconds = 30;
    private const int MaximumTimeoutSeconds = 300;
    private const int MaximumStandardOutputCharacters = 1_000_000;
    private const int MaximumStandardErrorCharacters = 64_000;

    public static Task<string> RunAsync(
        string scriptName,
        params string[] arguments)
    {
        return RunAsync(scriptName, CancellationToken.None, arguments);
    }

    public static async Task<string> RunAsync(
        string scriptName,
        CancellationToken cancellationToken,
        params string[] arguments)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(scriptName);
        ArgumentNullException.ThrowIfNull(arguments);

        string scriptPath = ResolveScriptPath(scriptName);
        PythonInterpreter interpreter = ResolvePythonInterpreter();
        TimeSpan timeout = ResolveTimeout();

        ProcessStartInfo startInfo = new()
        {
            FileName = interpreter.ExecutablePath,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true,
            StandardOutputEncoding = Encoding.UTF8,
            StandardErrorEncoding = Encoding.UTF8
        };

        foreach (string prefixArgument in interpreter.PrefixArguments)
            startInfo.ArgumentList.Add(prefixArgument);

        startInfo.ArgumentList.Add(scriptPath);

        foreach (string argument in arguments)
            startInfo.ArgumentList.Add(argument);

        using Process process = new() { StartInfo = startInfo };

        try
        {
            if (!process.Start())
                throw new InvalidOperationException("Python did not start.");
        }
        catch (Win32Exception ex)
        {
            throw new InvalidOperationException(
                $"Python could not be started from '{interpreter.ExecutablePath}'. " +
                $"Set {PythonPathEnvironmentVariable} to a valid Python executable.",
                ex);
        }

        using CancellationTokenSource timeoutSource = new(timeout);
        using CancellationTokenSource linkedSource =
            CancellationTokenSource.CreateLinkedTokenSource(
                cancellationToken,
                timeoutSource.Token);

        Task<string> outputTask = ReadBoundedAsync(
            process.StandardOutput,
            MaximumStandardOutputCharacters,
            linkedSource.Token,
            "standard output");

        Task<string> errorTask = ReadBoundedAsync(
            process.StandardError,
            MaximumStandardErrorCharacters,
            linkedSource.Token,
            "standard error");

        try
        {
            await process.WaitForExitAsync(linkedSource.Token);

            string output = await outputTask;
            string error = await errorTask;

            if (process.ExitCode != 0)
            {
                throw new InvalidOperationException(
                    $"Python exited with code {process.ExitCode}:\n{error.Trim()}");
            }

            return output.Trim();
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            KillProcess(process);
            throw new TimeoutException(
                $"Python did not finish within {timeout.TotalSeconds:0} seconds.");
        }
        catch
        {
            KillProcess(process);
            throw;
        }
    }

    private static string ResolveScriptPath(string scriptName)
    {
        string baseDirectory = Path.GetFullPath(AppContext.BaseDirectory);
        string scriptPath = Path.GetFullPath(Path.Combine(baseDirectory, scriptName));
        string allowedPrefix = baseDirectory.TrimEnd(
            Path.DirectorySeparatorChar,
            Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar;

        if (!scriptPath.StartsWith(allowedPrefix, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "The Python script must be located inside the application directory.");
        }

        if (!File.Exists(scriptPath))
            throw new FileNotFoundException("The Python script was not found.", scriptPath);

        return scriptPath;
    }

    private static PythonInterpreter ResolvePythonInterpreter()
    {
        string? configuredPath = Environment.GetEnvironmentVariable(
            PythonPathEnvironmentVariable);

        if (!string.IsNullOrWhiteSpace(configuredPath))
        {
            string fullConfiguredPath = Path.GetFullPath(
                Environment.ExpandEnvironmentVariables(configuredPath.Trim().Trim('"')));

            if (!File.Exists(fullConfiguredPath))
            {
                throw new FileNotFoundException(
                    $"{PythonPathEnvironmentVariable} points to a Python executable that does not exist.",
                    fullConfiguredPath);
            }

            return new PythonInterpreter(fullConfiguredPath, Array.Empty<string>());
        }

        foreach (string executableName in new[] { "python.exe", "python3.exe" })
        {
            string? resolvedPath = FindOnPath(executableName);
            if (resolvedPath is not null)
                return new PythonInterpreter(resolvedPath, Array.Empty<string>());
        }

        string? launcherPath = FindOnPath("py.exe");

        if (launcherPath is null)
        {
            string windowsLauncher = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.Windows),
                "py.exe");

            if (File.Exists(windowsLauncher))
                launcherPath = windowsLauncher;
        }

        if (launcherPath is not null)
            return new PythonInterpreter(launcherPath, new[] { "-3" });

        throw new FileNotFoundException(
            "Python 3 could not be found. Install Python 3 and add it to PATH, " +
            $"or set {PythonPathEnvironmentVariable} to the full python.exe path.");
    }

    private static string? FindOnPath(string executableName)
    {
        string? pathValue = Environment.GetEnvironmentVariable("PATH");

        if (string.IsNullOrWhiteSpace(pathValue))
            return null;

        foreach (string rawDirectory in pathValue.Split(Path.PathSeparator))
        {
            string directory = rawDirectory.Trim().Trim('"');

            if (directory.Length == 0)
                continue;

            try
            {
                string candidate = Path.GetFullPath(Path.Combine(directory, executableName));
                if (File.Exists(candidate))
                    return candidate;
            }
            catch (Exception ex) when (
                ex is ArgumentException or NotSupportedException or PathTooLongException)
            {
                // Ignore malformed PATH entries and keep searching.
            }
        }

        return null;
    }

    private static TimeSpan ResolveTimeout()
    {
        string? configuredValue = Environment.GetEnvironmentVariable(
            TimeoutEnvironmentVariable);

        if (!int.TryParse(configuredValue, out int seconds))
            seconds = DefaultTimeoutSeconds;

        seconds = Math.Clamp(seconds, 1, MaximumTimeoutSeconds);
        return TimeSpan.FromSeconds(seconds);
    }

    private static async Task<string> ReadBoundedAsync(
        StreamReader reader,
        int maximumCharacters,
        CancellationToken cancellationToken,
        string streamName)
    {
        char[] buffer = new char[4096];
        StringBuilder value = new();

        while (true)
        {
            int charactersRead = await reader.ReadAsync(
                buffer.AsMemory(0, buffer.Length),
                cancellationToken);

            if (charactersRead == 0)
                return value.ToString();

            if (value.Length + charactersRead > maximumCharacters)
            {
                throw new InvalidDataException(
                    $"Python {streamName} exceeded the allowed size of " +
                    $"{maximumCharacters:N0} characters.");
            }

            value.Append(buffer, 0, charactersRead);
        }
    }

    private static void KillProcess(Process process)
    {
        try
        {
            if (!process.HasExited)
                process.Kill(entireProcessTree: true);
        }
        catch (InvalidOperationException)
        {
            // The process already exited between the check and the kill request.
        }
    }

    private sealed record PythonInterpreter(
        string ExecutablePath,
        IReadOnlyList<string> PrefixArguments);
}
