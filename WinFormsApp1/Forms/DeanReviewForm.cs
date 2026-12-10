namespace WinFormsApp1;

public partial class DeanReviewForm : Form
{
    private readonly AppealCase currentAppeal;
    private readonly string currentFilePath;

    public DeanReviewForm()
        : this(new AppealCase(), string.Empty)
    {
    }

    public DeanReviewForm(AppealCase appeal, string filePath)
    {
        InitializeComponent();
        currentAppeal = appeal ?? throw new ArgumentNullException(nameof(appeal));
        currentFilePath = filePath;

        reviewControl.PrimaryActionRequested += (_, _) => CompleteReview();
        reviewControl.SaveDraftRequested += (_, _) => SaveDraft();
        reviewControl.KeywordSearchRequested += (_, _) => OpenKeywordSearch();
        reviewControl.KeywordSearchVisible = true;
        Load += DeanReviewForm_Load;
    }

    private void DeanReviewForm_Load(object? sender, EventArgs e)
    {
        if (!AppSession.HasRole(UserRole.Dean))
        {
            MessageBox.Show("Only a signed-in dean can access this form.", "Access denied");
            BeginInvoke(Close);
            return;
        }

        DisplayAppeal();
        ApplyPermissions();
    }

    private void DisplayAppeal()
    {
        reviewControl.StudentName = currentAppeal.StudentName;
        reviewControl.StudentId = currentAppeal.StudentId;
        reviewControl.Course = $"{currentAppeal.CourseNumber} - {currentAppeal.CourseTitle}";
        reviewControl.ReviewerName = "Dean / Designate";
        reviewControl.Delivery = !string.IsNullOrWhiteSpace(currentAppeal.AcademicTerm)
            ? currentAppeal.AcademicTerm
            : currentAppeal.OpenLearningStartDate.HasValue
                ? $"Open Learning - {currentAppeal.OpenLearningStartDate.Value:d}"
                : "Not specified";
        reviewControl.AppealContext =
            $"Student appeal:\r\n{currentAppeal.AppealSummary}\r\n\r\n" +
            $"Resolution requested:\r\n{currentAppeal.ResolutionSought}\r\n\r\n" +
            $"Instructor response ({currentAppeal.InstructorReviewStatus}):\r\n{currentAppeal.InstructorResponse}\r\n\r\n" +
            $"Chair response ({currentAppeal.ChairReviewStatus}):\r\n{currentAppeal.ChairResponse}";
        reviewControl.ResponseText = currentAppeal.DeanResponse;
        reviewControl.SelectedStatus = currentAppeal.DeanReviewStatus;
        reviewControl.SetSavedDocuments(
            currentAppeal.Attachments
                .Where(item => item.Stage == AppealStage.Dean.ToString())
                .Select(item => item.OriginalFileName));
    }

    private void ApplyPermissions()
    {
        reviewControl.EditingEnabled =
            AppSession.HasRole(UserRole.Dean) &&
            currentAppeal.CurrentStage == AppealStage.Dean;
    }

    private void SaveDraft()
    {
        if (!CanEdit() || !HasFile())
            return;

        try
        {
            CopyReviewToAppeal();
            SaveNewAttachments();
            AppealFileService.RecordActivity(currentAppeal, AppealStage.Dean, "Dean draft saved");
            AppealFileService.Save(currentFilePath, currentAppeal);
            MessageBox.Show("Dean draft saved.", "Draft saved");
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private void CompleteReview()
    {
        if (!CanEdit() || !HasFile())
            return;

        if (string.IsNullOrWhiteSpace(reviewControl.ResponseText) ||
            string.IsNullOrWhiteSpace(reviewControl.SelectedStatus) ||
            reviewControl.SelectedStatus == "Select a status")
        {
            MessageBox.Show("Enter a response and select a status before completing the review.");
            return;
        }

        if (MessageBox.Show(
                "Completing this review will lock every stage of the appeal. Continue?",
                "Complete appeal",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning) != DialogResult.Yes)
            return;

        try
        {
            CopyReviewToAppeal();
            SaveNewAttachments();
            AppealFileService.RecordActivity(currentAppeal, AppealStage.Dean, "Dean review completed");
            currentAppeal.DeanSubmittedAt = DateTime.Now;
            currentAppeal.CurrentStage = AppealStage.Completed;
            AppealFileService.Save(currentFilePath, currentAppeal);
            ApplyPermissions();
            MessageBox.Show("The academic appeal process is complete.", "Appeal completed");
            Close();
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private void CopyReviewToAppeal()
    {
        currentAppeal.DeanResponse = reviewControl.ResponseText.Trim();
        currentAppeal.DeanReviewStatus = reviewControl.SelectedStatus;
    }

    private void SaveNewAttachments()
    {
        AppealFileService.AddAttachments(
            currentFilePath,
            currentAppeal,
            reviewControl.SelectedDocumentPaths,
            AppealStage.Dean);
    }

    private void OpenKeywordSearch()
    {
        string directory = Path.GetDirectoryName(currentFilePath)
            ?? AppealFileService.DefaultAppealsDirectory;
        new KeywordSearchForm(directory, "Dean").ShowDialog(this);
    }

    private bool CanEdit()
    {
        if (AppSession.HasRole(UserRole.Dean) &&
            currentAppeal.CurrentStage == AppealStage.Dean)
            return true;

        MessageBox.Show("This dean section is view-only.");
        return false;
    }

    private bool HasFile()
    {
        if (!string.IsNullOrWhiteSpace(currentFilePath))
            return true;

        MessageBox.Show("No appeal file is associated with this form.");
        return false;
    }

    private static void ShowError(Exception ex)
    {
        MessageBox.Show($"The dean response could not be saved.\n\n{ex.Message}", "Appeal system error");
    }

    private void reviewControl_Load(object? sender, EventArgs e)
    {
    }

    private void DeanReviewForm_Load_1(object sender, EventArgs e)
    {

    }
}
