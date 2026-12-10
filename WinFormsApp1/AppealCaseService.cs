using System.Text.Json;
using System.Text.Json.Serialization;

namespace WinFormsApp1;

public static class AppealFileService
{
    // Attachment policy is enforced here rather than relying on the file-picker
    // filter, which can be bypassed. Each stage may add up to 10 files, and each
    // file may be at most 10 MiB.
    public const int MaximumAttachmentsPerStage = 10;
    public const long MaximumAttachmentSizeBytes = 10L * 1024L * 1024L;

    private static readonly HashSet<string> AllowedAttachmentExtensionSet = new(
        new[] { ".pdf", ".doc", ".docx", ".txt", ".png", ".jpg", ".jpeg" },
        StringComparer.OrdinalIgnoreCase);

    public static IReadOnlyCollection<string> AllowedAttachmentExtensions { get; } =
        Array.AsReadOnly(AllowedAttachmentExtensionSet.OrderBy(value => value).ToArray());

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
        string temporaryPath = $"{filePath}.{Guid.NewGuid():N}.tmp";

        try
        {
            // Write beside the destination and replace it only after the full
            // JSON document has been flushed. This prevents a crash or power
            // loss from leaving a half-written appeal file.
            File.WriteAllText(temporaryPath, json);
            File.Move(temporaryPath, filePath, overwrite: true);
        }
        finally
        {
            if (File.Exists(temporaryPath))
                File.Delete(temporaryPath);
        }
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
        ArgumentException.ThrowIfNullOrWhiteSpace(appealFilePath);
        ArgumentNullException.ThrowIfNull(appeal);
        ArgumentNullException.ThrowIfNull(sourcePaths);

        string fullAppealPath = Path.GetFullPath(appealFilePath);
        string? appealDirectory = Path.GetDirectoryName(fullAppealPath);

        if (string.IsNullOrWhiteSpace(appealDirectory))
            throw new InvalidOperationException("The appeal file does not have a valid directory.");

        string safeCaseId = CreateSafeCaseDirectoryName(appeal.CaseId);
        string attachmentDirectory = Path.GetFullPath(Path.Combine(
            appealDirectory,
            $"{safeCaseId}_Attachments"));

        EnsurePathIsInsideDirectory(attachmentDirectory, appealDirectory);

        string stageName = stage.ToString();
        int existingCount = appeal.Attachments.Count(item => item.Stage == stageName);

        List<ValidatedAttachment> validatedAttachments = new();

        foreach (string sourcePath in sourcePaths
                     .Where(path => !string.IsNullOrWhiteSpace(path))
                     .Select(Path.GetFullPath)
                     .Distinct(StringComparer.OrdinalIgnoreCase))
        {
            if (!File.Exists(sourcePath))
                throw new FileNotFoundException("The selected attachment was not found.", sourcePath);

            string originalName = Path.GetFileName(sourcePath);
            string extension = Path.GetExtension(originalName);

            if (!AllowedAttachmentExtensionSet.Contains(extension))
            {
                throw new InvalidDataException(
                    $"'{originalName}' is not an allowed attachment type. Allowed types: " +
                    string.Join(", ", AllowedAttachmentExtensions));
            }

            FileInfo sourceFile = new(sourcePath);

            if (sourceFile.Length > MaximumAttachmentSizeBytes)
            {
                throw new InvalidDataException(
                    $"'{originalName}' is larger than the 10 MiB attachment limit.");
            }

            if (appeal.Attachments.Any(item =>
                    item.Stage == stageName &&
                    string.Equals(
                        item.OriginalFileName,
                        originalName,
                        StringComparison.OrdinalIgnoreCase)))
            {
                continue;
            }

            validatedAttachments.Add(new ValidatedAttachment(
                sourcePath,
                originalName,
                extension.ToLowerInvariant()));
        }

        if (existingCount + validatedAttachments.Count > MaximumAttachmentsPerStage)
        {
            throw new InvalidOperationException(
                $"A maximum of {MaximumAttachmentsPerStage} attachments is allowed per stage. " +
                $"This stage already has {existingCount} attachment(s).");
        }

        if (validatedAttachments.Count == 0)
            return;

        Directory.CreateDirectory(attachmentDirectory);

        foreach (ValidatedAttachment attachment in validatedAttachments)
        {
            string storedName = $"{Guid.NewGuid():N}{attachment.Extension}";
            string destinationPath = Path.GetFullPath(Path.Combine(
                attachmentDirectory,
                storedName));

            EnsurePathIsInsideDirectory(destinationPath, attachmentDirectory);

            using (FileStream sourceStream = new(
                       attachment.SourcePath,
                       FileMode.Open,
                       FileAccess.Read,
                       FileShare.Read))
            {
                if (sourceStream.Length > MaximumAttachmentSizeBytes)
                {
                    throw new InvalidDataException(
                        $"'{attachment.OriginalName}' became larger than the 10 MiB " +
                        "attachment limit before it could be copied.");
                }

                using FileStream destinationStream = new(
                    destinationPath,
                    FileMode.CreateNew,
                    FileAccess.Write,
                    FileShare.None);

                sourceStream.CopyTo(destinationStream);
            }

            appeal.Attachments.Add(new AppealAttachment
            {
                Stage = stageName,
                OriginalFileName = attachment.OriginalName,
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

    private static string CreateSafeCaseDirectoryName(string caseId)
    {
        string safeValue = new(
            (caseId ?? string.Empty)
            .Where(character =>
                char.IsLetterOrDigit(character) || character is '-' or '_')
            .Take(64)
            .ToArray());

        return safeValue.Length == 0 ? "case" : safeValue;
    }

    private static void EnsurePathIsInsideDirectory(string path, string directory)
    {
        string directoryPrefix = Path.GetFullPath(directory).TrimEnd(
            Path.DirectorySeparatorChar,
            Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar;

        if (!Path.GetFullPath(path).StartsWith(
                directoryPrefix,
                StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "The attachment storage path is outside the appeal directory.");
        }
    }

    private sealed record ValidatedAttachment(
        string SourcePath,
        string OriginalName,
        string Extension);

    public static AppealCase Load(string filePath)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException("The appeal file was not found.", filePath);

        string json = File.ReadAllText(filePath);

        return JsonSerializer.Deserialize<AppealCase>(json, Options)
            ?? throw new InvalidDataException("The selected file is not a valid appeal file.");
    }
}
