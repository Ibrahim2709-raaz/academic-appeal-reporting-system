namespace WinFormsApp1;

public enum UserRole
{
    Student,
    Instructor,
    Chair,
    Dean,
    Administrator
}

public static class AppealAccess
{
    public static bool CanOpen(UserAccount account, AppealCase appeal)
    {
        return account.Role switch
        {
            UserRole.Student =>
                string.Equals(
                    appeal.StudentUsername,
                    account.Username,
                    StringComparison.OrdinalIgnoreCase),
            UserRole.Instructor =>
                appeal.CurrentStage >= AppealStage.Instructor &&
                string.Equals(
                    appeal.AssignedInstructorUsername,
                    account.Username,
                    StringComparison.OrdinalIgnoreCase),
            UserRole.Chair => appeal.CurrentStage >= AppealStage.Chair,
            UserRole.Dean => appeal.CurrentStage >= AppealStage.Dean,
            UserRole.Administrator => true,
            _ => false
        };
    }
}
