using System.Text.Json;
using System.Text.Json.Serialization;

namespace WinFormsApp1;

public static class AppealFileService
{
    public static string DefaultAppealsDirectory { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
        "Appeal Reporting System",
        "Appeals");

    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public static void Save(string filePath, AppealCase appeal)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException("A file path is required.", nameof(filePath));

        ArgumentNullException.ThrowIfNull(appeal);

        string? directory = Path.GetDirectoryName(filePath);

        if (!string.IsNullOrWhiteSpace(directory))
            Directory.CreateDirectory(directory);

        appeal.LastUpdatedAt = DateTime.Now;

        string json = JsonSerializer.Serialize(appeal, Options);
        File.WriteAllText(filePath, json);
    }

    public static IReadOnlyList<string> GetAppealFiles(string directory)
    {
        if (!Directory.Exists(directory))
            return Array.Empty<string>();

        return Directory.GetFiles(directory, "*.json", SearchOption.TopDirectoryOnly)
            .OrderBy(path => path, StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }

    public static void AddAttachments(
        string appealFilePath,
        AppealCase appeal,
        IEnumerable<string> sourcePaths,
        AppealStage stage)
    {
        string? appealDirectory = Path.GetDirectoryName(appealFilePath);

        if (string.IsNullOrWhiteSpace(appealDirectory))
            throw new InvalidOperationException("The appeal file does not have a valid directory.");

        string attachmentDirectory = Path.Combine(
            appealDirectory,
            $"{appeal.CaseId}_Attachments");

        Directory.CreateDirectory(attachmentDirectory);

        foreach (string sourcePath in sourcePaths.Distinct(StringComparer.OrdinalIgnoreCase))
        {
            if (!File.Exists(sourcePath))
                continue;

            string originalName = Path.GetFileName(sourcePath);

            if (appeal.Attachments.Any(item =>
                    item.Stage == stage.ToString() &&
                    string.Equals(
                        item.OriginalFileName,
                        originalName,
                        StringComparison.OrdinalIgnoreCase)))
            {
                continue;
            }

            string destinationPath = GetAvailableDestination(attachmentDirectory, originalName);
            File.Copy(sourcePath, destinationPath);

            appeal.Attachments.Add(new AppealAttachment
            {
                Stage = stage.ToString(),
                OriginalFileName = originalName,
                StoredPath = Path.GetRelativePath(appealDirectory, destinationPath),
                AddedAt = DateTime.Now
            });
        }
    }

    public static void RecordActivity(AppealCase appeal, AppealStage stage, string action)
    {
        appeal.ActivityHistory.Add(new AppealActivity
        {
            Timestamp = DateTime.Now,
            Stage = stage.ToString(),
            Action = action
        });
    }

    private static string GetAvailableDestination(string directory, string fileName)
    {
        string destination = Path.Combine(directory, fileName);

        if (!File.Exists(destination))
            return destination;

        string name = Path.GetFileNameWithoutExtension(fileName);
        string extension = Path.GetExtension(fileName);

        for (int number = 2; ; number++)
        {
            destination = Path.Combine(directory, $"{name}_{number}{extension}");

            if (!File.Exists(destination))
                return destination;
        }
    }

    public static AppealCase Load(string filePath)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException("The appeal file was not found.", filePath);

        string json = File.ReadAllText(filePath);

        return JsonSerializer.Deserialize<AppealCase>(json, Options)
            ?? throw new InvalidDataException("The selected file is not a valid appeal file.");
    }
}
