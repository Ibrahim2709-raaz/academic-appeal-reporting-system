using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace WinFormsApp1;

public static class AuthenticationService
{
    private const int Iterations = 100_000;
    private const int HashLength = 32;
    private const int MaximumFailedAttempts = 5;
    private static readonly TimeSpan LockoutDuration = TimeSpan.FromSeconds(30);
    private static readonly Dictionary<string, FailedSignInState> FailedSignIns =
        new(StringComparer.OrdinalIgnoreCase);
    private static readonly object FailedSignInsLock = new();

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
        return TryAuthenticate(username, password, out UserAccount? account, out _)
            ? account
            : null;
    }

    public static bool TryAuthenticate(
        string username,
        string password,
        out UserAccount? account,
        out string errorMessage)
    {
        account = null;
        errorMessage = string.Empty;

        string normalizedUsername = username.Trim();
        if (string.IsNullOrWhiteSpace(normalizedUsername) || string.IsNullOrEmpty(password))
        {
            errorMessage = "Enter both your username and password.";
            return false;
        }

        if (TryGetRemainingLockout(normalizedUsername, out TimeSpan remaining))
        {
            errorMessage = $"Too many unsuccessful attempts. Try again in {Math.Ceiling(remaining.TotalSeconds)} seconds.";
            return false;
        }

        EnsureDemoAccountsExist();

        UserAccount? candidate = LoadAccounts().FirstOrDefault(item =>
            string.Equals(item.Username, normalizedUsername, StringComparison.OrdinalIgnoreCase));

        bool passwordMatches = false;
        if (candidate is not null)
        {
            byte[] salt = Convert.FromBase64String(candidate.Salt);
            byte[] expectedHash = Convert.FromBase64String(candidate.PasswordHash);
            byte[] actualHash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                Iterations,
                HashAlgorithmName.SHA256,
                HashLength);

            passwordMatches = CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
        }

        if (!passwordMatches)
        {
            RecordFailedSignIn(normalizedUsername);
            errorMessage = "The username or password is incorrect.";
            return false;
        }

        lock (FailedSignInsLock)
            FailedSignIns.Remove(normalizedUsername);

        account = candidate;
        return true;
    }

    private static bool TryGetRemainingLockout(string username, out TimeSpan remaining)
    {
        lock (FailedSignInsLock)
        {
            if (!FailedSignIns.TryGetValue(username, out FailedSignInState? state) ||
                state.LockedUntil is null)
            {
                remaining = TimeSpan.Zero;
                return false;
            }

            remaining = state.LockedUntil.Value - DateTimeOffset.UtcNow;
            if (remaining > TimeSpan.Zero)
                return true;

            FailedSignIns.Remove(username);
            remaining = TimeSpan.Zero;
            return false;
        }
    }

    private static void RecordFailedSignIn(string username)
    {
        lock (FailedSignInsLock)
        {
            if (!FailedSignIns.TryGetValue(username, out FailedSignInState? state))
            {
                state = new FailedSignInState();
                FailedSignIns[username] = state;
            }

            state.Attempts++;
            if (state.Attempts >= MaximumFailedAttempts)
                state.LockedUntil = DateTimeOffset.UtcNow.Add(LockoutDuration);
        }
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

    private sealed class FailedSignInState
    {
        public int Attempts { get; set; }
        public DateTimeOffset? LockedUntil { get; set; }
    }
}
