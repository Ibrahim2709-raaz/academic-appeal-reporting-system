using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace WinFormsApp1;

public static class AuthenticationService
{
    private const int Iterations = 100_000;
    private const int HashLength = 32;

    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public static string AccountsFilePath { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "AppealReportingSystem",
        "users.json");

    public static UserAccount? Authenticate(string username, string password)
    {
        EnsureDemoAccountsExist();

        UserAccount? account = LoadAccounts().FirstOrDefault(item =>
            string.Equals(item.Username, username.Trim(), StringComparison.OrdinalIgnoreCase));

        if (account is null)
            return null;

        byte[] salt = Convert.FromBase64String(account.Salt);
        byte[] expectedHash = Convert.FromBase64String(account.PasswordHash);
        byte[] actualHash = Rfc2898DeriveBytes.Pbkdf2(
            password,
            salt,
            Iterations,
            HashAlgorithmName.SHA256,
            HashLength);

        return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash)
            ? account
            : null;
    }

    public static void EnsureDemoAccountsExist()
    {
        if (File.Exists(AccountsFilePath))
            return;

        string? directory = Path.GetDirectoryName(AccountsFilePath);
        if (!string.IsNullOrWhiteSpace(directory))
            Directory.CreateDirectory(directory);

        File.WriteAllText(
            AccountsFilePath,
            JsonSerializer.Serialize(CreateDemoAccounts(), Options));
    }

    private static IReadOnlyList<UserAccount> LoadAccounts()
    {
        string json = File.ReadAllText(AccountsFilePath);
        return JsonSerializer.Deserialize<List<UserAccount>>(json, Options) ?? new();
    }

    private static List<UserAccount> CreateDemoAccounts()
    {
        return new List<UserAccount>
        {
            Create("student1", "Demo Student", UserRole.Student,
                "moU+LW8pFFzrsNplvbOISA==", "fb5ZiLXRKWkFm/JR4x4B62Z5RieTwMMaucj3H8HsIUk="),
            Create("instructor1", "Demo Instructor", UserRole.Instructor,
                "Et0rGDOhaHv1sSRMHtX8xg==", "0VQ6Tt2aSlARm9EB3LCwFUuEdBkYvdmUubIBiZsPfwg="),
            Create("chair1", "Demo Chair", UserRole.Chair,
                "BRByU3d6jMmjnAGmQGf9Nw==", "p0uR8Mq6fsYYIJDJ66Sk0hQlYHf4itUsBxPbTbykW/0="),
            Create("dean1", "Demo Dean", UserRole.Dean,
                "yxtW38wj1blDdL29c0Vp5Q==", "vdcTcbBg+zDAVr69QwPkEnwPGKrO9V12A5qOQIMylOI="),
            Create("admin1", "Demo Administrator", UserRole.Administrator,
                "BSPgW2rFSPwo8XlOqOoO4w==", "WZtiNg6uixKbmdrN+u5DCjZT9RVQoNLLMEHEKsUr64o=")
        };
    }

    private static UserAccount Create(
        string username,
        string displayName,
        UserRole role,
        string salt,
        string passwordHash)
    {
        return new UserAccount
        {
            Username = username,
            DisplayName = displayName,
            Role = role,
            Salt = salt,
            PasswordHash = passwordHash
        };
    }
}
