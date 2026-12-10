using System.Net.Mail;

namespace WinFormsApp1;

public sealed record AppealWorkflowResult(bool Succeeded, string ErrorMessage)
{
    public static AppealWorkflowResult Success() => new(true, string.Empty);

    public static AppealWorkflowResult Failure(string message) => new(false, message);
}

public static class AppealWorkflowPolicy
{
    public static bool IsAllowedTransition(AppealStage currentStage, AppealStage nextStage)
    {
        return (currentStage, nextStage) switch
        {
            (AppealStage.Student, AppealStage.Instructor) => true,
            (AppealStage.Instructor, AppealStage.Chair) => true,
            (AppealStage.Chair, AppealStage.Dean) => true,
            (AppealStage.Dean, AppealStage.Completed) => true,
            _ => false
        };
    }

    public static UserRole? RequiredRole(AppealStage stage)
    {
        return stage switch
        {
            AppealStage.Student => UserRole.Student,
            AppealStage.Instructor => UserRole.Instructor,
            AppealStage.Chair => UserRole.Chair,
            AppealStage.Dean => UserRole.Dean,
            _ => null
        };
    }
}

public sealed class AppealWorkflowService
{
    private const string UnselectedStatus = "Select a status";
    private readonly Func<DateTime> nowProvider;

    public AppealWorkflowService(Func<DateTime>? nowProvider = null)
    {
        this.nowProvider = nowProvider ?? (() => DateTime.Now);
    }

    public bool CanEdit(AppealCase appeal, UserAccount? actor, AppealStage stage)
    {
        if (appeal is null || actor is null || appeal.CurrentStage != stage)
            return false;

        if (AppealWorkflowPolicy.RequiredRole(stage) != actor.Role)
            return false;

        return stage switch
        {
            AppealStage.Student => UserOwnsStudentSection(appeal, actor),
            AppealStage.Instructor => UserOwnsInstructorSection(appeal, actor),
            AppealStage.Chair => true,
            AppealStage.Dean => true,
            _ => false
        };
    }

    public AppealWorkflowResult SubmitStudent(
        AppealCase appeal,
        UserAccount? actor,
        string assignedInstructorUsername)
    {
        AppealWorkflowResult accessResult = ValidateAccess(
            appeal,
            actor,
            AppealStage.Student,
            "student");

        if (!accessResult.Succeeded)
            return accessResult;

        string? missingField = FirstMissing(
            (appeal.StudentName, "student name"),
            (appeal.StudentId, "student ID"),
            (appeal.StudentEmail, "student email"),
            (appeal.CourseNumber, "course number"),
            (appeal.CourseTitle, "course title"),
            (appeal.InstructorName, "instructor name"),
            (appeal.AppealSummary, "appeal summary"),
            (appeal.ResolutionSought, "requested resolution"));

        if (missingField is not null)
            return AppealWorkflowResult.Failure($"The {missingField} is required before submission.");

        if (!MailAddress.TryCreate(appeal.StudentEmail.Trim(), out _))
            return AppealWorkflowResult.Failure("Enter a valid student email address before submission.");

        if (string.IsNullOrWhiteSpace(appeal.AcademicTerm) &&
            !appeal.OpenLearningStartDate.HasValue)
        {
            return AppealWorkflowResult.Failure(
                "Select an academic term or an Open Learning start date before submission.");
        }

        if (string.IsNullOrWhiteSpace(assignedInstructorUsername))
            return AppealWorkflowResult.Failure("An instructor must be assigned before submission.");

        appeal.AssignedInstructorUsername = assignedInstructorUsername.Trim();
        return CompleteTransition(
            appeal,
            actor!,
            AppealStage.Student,
            AppealStage.Instructor,
            "Student section submitted",
            timestamp => appeal.StudentSubmittedAt = timestamp);
    }

    public AppealWorkflowResult SubmitInstructor(AppealCase appeal, UserAccount? actor)
    {
        AppealWorkflowResult accessResult = ValidateAccess(
            appeal,
            actor,
            AppealStage.Instructor,
            "instructor");

        if (!accessResult.Succeeded)
            return accessResult;

        AppealWorkflowResult contentResult = ValidateReview(
            appeal.InstructorResponse,
            appeal.InstructorReviewStatus,
            "instructor");

        if (!contentResult.Succeeded)
            return contentResult;

        return CompleteTransition(
            appeal,
            actor!,
            AppealStage.Instructor,
            AppealStage.Chair,
            "Instructor response submitted",
            timestamp => appeal.InstructorSubmittedAt = timestamp);
    }

    public AppealWorkflowResult SubmitChair(AppealCase appeal, UserAccount? actor)
    {
        AppealWorkflowResult accessResult = ValidateAccess(
            appeal,
            actor,
            AppealStage.Chair,
            "chair");

        if (!accessResult.Succeeded)
            return accessResult;

        AppealWorkflowResult contentResult = ValidateReview(
            appeal.ChairResponse,
            appeal.ChairReviewStatus,
            "chair");

        if (!contentResult.Succeeded)
            return contentResult;

        return CompleteTransition(
            appeal,
            actor!,
            AppealStage.Chair,
            AppealStage.Dean,
            "Chair response submitted",
            timestamp => appeal.ChairSubmittedAt = timestamp);
    }

    public AppealWorkflowResult SubmitDean(AppealCase appeal, UserAccount? actor)
    {
        AppealWorkflowResult accessResult = ValidateAccess(
            appeal,
            actor,
            AppealStage.Dean,
            "dean");

        if (!accessResult.Succeeded)
            return accessResult;

        AppealWorkflowResult contentResult = ValidateReview(
            appeal.DeanResponse,
            appeal.DeanReviewStatus,
            "dean");

        if (!contentResult.Succeeded)
            return contentResult;

        return CompleteTransition(
            appeal,
            actor!,
            AppealStage.Dean,
            AppealStage.Completed,
            "Dean review completed",
            timestamp => appeal.DeanSubmittedAt = timestamp);
    }

    private AppealWorkflowResult ValidateAccess(
        AppealCase appeal,
        UserAccount? actor,
        AppealStage stage,
        string sectionName)
    {
        if (appeal is null)
            return AppealWorkflowResult.Failure("No appeal was supplied.");

        if (actor is null)
            return AppealWorkflowResult.Failure("Sign in before submitting an appeal section.");

        UserRole? requiredRole = AppealWorkflowPolicy.RequiredRole(stage);
        if (requiredRole is null || actor.Role != requiredRole)
        {
            return AppealWorkflowResult.Failure(
                $"Only a signed-in {sectionName} user can submit this section.");
        }

        if (appeal.CurrentStage != stage)
        {
            return AppealWorkflowResult.Failure(
                $"This appeal is at the {appeal.CurrentStage} stage, so the {sectionName} section is locked.");
        }

        if (!CanEdit(appeal, actor, stage))
        {
            return AppealWorkflowResult.Failure(
                "This appeal is assigned to another user and can only be viewed.");
        }

        return AppealWorkflowResult.Success();
    }

    private AppealWorkflowResult CompleteTransition(
        AppealCase appeal,
        UserAccount actor,
        AppealStage currentStage,
        AppealStage nextStage,
        string action,
        Action<DateTime> setSubmittedAt)
    {
        if (!AppealWorkflowPolicy.IsAllowedTransition(currentStage, nextStage) ||
            appeal.CurrentStage != currentStage)
        {
            return AppealWorkflowResult.Failure(
                $"The transition from {appeal.CurrentStage} to {nextStage} is not allowed.");
        }

        DateTime now = nowProvider();
        setSubmittedAt(now);
        AddActivity(appeal, currentStage, $"{action} by {actor.Username}", now);
        appeal.CurrentStage = nextStage;
        appeal.LastUpdatedAt = now;

        return AppealWorkflowResult.Success();
    }

    private static AppealWorkflowResult ValidateReview(
        string response,
        string status,
        string sectionName)
    {
        if (string.IsNullOrWhiteSpace(response))
        {
            return AppealWorkflowResult.Failure(
                $"Enter the {sectionName} response before submitting.");
        }

        if (string.IsNullOrWhiteSpace(status) ||
            string.Equals(status.Trim(), UnselectedStatus, StringComparison.OrdinalIgnoreCase))
        {
            return AppealWorkflowResult.Failure(
                $"Select a {sectionName} review status before submitting.");
        }

        return AppealWorkflowResult.Success();
    }

    private static bool UserOwnsStudentSection(AppealCase appeal, UserAccount actor)
    {
        return !string.IsNullOrWhiteSpace(appeal.StudentUsername) &&
               string.Equals(
                   appeal.StudentUsername,
                   actor.Username,
                   StringComparison.OrdinalIgnoreCase);
    }

    private static bool UserOwnsInstructorSection(AppealCase appeal, UserAccount actor)
    {
        return !string.IsNullOrWhiteSpace(appeal.AssignedInstructorUsername) &&
               string.Equals(
                   appeal.AssignedInstructorUsername,
                   actor.Username,
                   StringComparison.OrdinalIgnoreCase);
    }

    private static string? FirstMissing(params (string Value, string Label)[] fields)
    {
        return fields
            .FirstOrDefault(field => string.IsNullOrWhiteSpace(field.Value))
            .Label;
    }

    private static void AddActivity(
        AppealCase appeal,
        AppealStage stage,
        string action,
        DateTime timestamp)
    {
        appeal.ActivityHistory ??= new List<AppealActivity>();
        appeal.ActivityHistory.Add(new AppealActivity
        {
            Timestamp = timestamp,
            Stage = stage.ToString(),
            Action = action
        });
    }
}
