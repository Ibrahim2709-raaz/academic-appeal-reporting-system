using System.Diagnostics;

namespace WinFormsApp1;

public static class PythonRunner
{
    private const string PythonEnvironmentVariable = "PYTHON_EXECUTABLE";

    public static async Task<string> RunAsync(
        string scriptName,
        params string[] arguments)
    {
        string scriptPath = Path.Combine(
            AppContext.BaseDirectory,
            scriptName);

        if (!File.Exists(scriptPath))
        {
            throw new FileNotFoundException(
                $"Python script was not found:\n{scriptPath}");
        }

        string pythonExecutable =
            Environment.GetEnvironmentVariable(PythonEnvironmentVariable)
            ?? "python";

        ProcessStartInfo startInfo = new()
        {
            FileName = pythonExecutable,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        startInfo.ArgumentList.Add(scriptPath);

        foreach (string argument in arguments)
        {
            startInfo.ArgumentList.Add(argument);
        }

        using Process process = new()
        {
            StartInfo = startInfo
        };

        try
        {
            process.Start();
        }
        catch (System.ComponentModel.Win32Exception exception)
        {
            throw new InvalidOperationException(
                "Python could not be started. Add Python to PATH or set " +
                $"{PythonEnvironmentVariable} to the Python executable.",
                exception);
        }

        Task<string> outputTask =
            process.StandardOutput.ReadToEndAsync();

        Task<string> errorTask =
            process.StandardError.ReadToEndAsync();

        await process.WaitForExitAsync();

        string output = await outputTask;
        string error = await errorTask;

        if (process.ExitCode != 0)
        {
            throw new InvalidOperationException(
                $"Python exited with code {process.ExitCode}:\n{error}");
        }

        return output.Trim();
    }
}
