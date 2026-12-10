namespace WinFormsApp1;

public sealed class UserAccount
{
    public string Username { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Salt { get; set; } = string.Empty;
    public UserRole Role { get; set; }
}

public static class AppSession
{
    public static UserAccount? CurrentUser { get; private set; }

    public static bool IsAuthenticated => CurrentUser is not null;

    public static void SignIn(UserAccount account)
    {
        CurrentUser = account ?? throw new ArgumentNullException(nameof(account));
    }

    public static void SignOut()
    {
        CurrentUser = null;
    }

    public static bool HasRole(UserRole role)
    {
        return CurrentUser?.Role == role;
    }
}
