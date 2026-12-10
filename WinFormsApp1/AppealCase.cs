namespace WinFormsApp1;

public enum AppealStage
{
    Student,
    Instructor,
    Chair,
    Dean,
    Completed
}

public sealed class AppealCase
{
    public string CaseId { get; set; } =
        Guid.NewGuid().ToString("N")[..8].ToUpperInvariant();

    public AppealStage CurrentStage { get; set; } = AppealStage.Student;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime LastUpdatedAt { get; set; } = DateTime.Now;

    // Student information
    public string StudentName { get; set; } = string.Empty;
    public string StudentUsername { get; set; } = string.Empty;
    public string StudentId { get; set; } = string.Empty;
    public string StudentEmail { get; set; } = string.Empty;
    public string StudentPhone { get; set; } = string.Empty;

    // Course information
    public string CourseNumber { get; set; } = string.Empty;
    public string CourseTitle { get; set; } = string.Empty;
    public string InstructorName { get; set; } = string.Empty;
    public string AssignedInstructorUsername { get; set; } = string.Empty;
    public string AcademicTerm { get; set; } = string.Empty;
    public DateTime? OpenLearningStartDate { get; set; }

    // Student appeal
    public string AppealSummary { get; set; } = string.Empty;
    public string ResolutionSought { get; set; } = string.Empty;
    public DateTime? StudentSubmittedAt { get; set; }

    // Later workflow stages
    public string InstructorResponse { get; set; } = string.Empty;
    public string InstructorReviewStatus { get; set; } = string.Empty;
    public DateTime? InstructorSubmittedAt { get; set; }
    public string ChairResponse { get; set; } = string.Empty;
    public string ChairReviewStatus { get; set; } = string.Empty;
    public DateTime? ChairSubmittedAt { get; set; }
    public string DeanResponse { get; set; } = string.Empty;
    public string DeanReviewStatus { get; set; } = string.Empty;
    public DateTime? DeanSubmittedAt { get; set; }

    public List<AppealAttachment> Attachments { get; set; } = new();
    public List<AppealActivity> ActivityHistory { get; set; } = new();
}

public sealed class AppealAttachment
{
    public string Stage { get; set; } = string.Empty;
    public string OriginalFileName { get; set; } = string.Empty;
    public string StoredPath { get; set; } = string.Empty;
    public DateTime AddedAt { get; set; } = DateTime.Now;
}

public sealed class AppealActivity
{
    public DateTime Timestamp { get; set; } = DateTime.Now;
    public string Stage { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
}
