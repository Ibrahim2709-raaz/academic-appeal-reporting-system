namespace WinFormsApp1;

public partial class ChairReviewForm : Form
{
    private readonly AppealCase currentAppeal;
    private readonly string currentFilePath;

    public ChairReviewForm()
        : this(new AppealCase(), string.Empty)
    {
    }

    public ChairReviewForm(AppealCase appeal, string filePath)
    {
        InitializeComponent();
        currentAppeal = appeal ?? throw new ArgumentNullException(nameof(appeal));
        currentFilePath = filePath;

        reviewControl.PrimaryActionRequested += (_, _) => SubmitResponse();
        reviewControl.SaveDraftRequested += (_, _) => SaveDraft();
        reviewControl.KeywordSearchRequested += (_, _) => OpenKeywordSearch();
        reviewControl.KeywordSearchVisible = true;
        Load += ChairReviewForm_Load;
    }

    private void ChairReviewForm_Load(object? sender, EventArgs e)
    {
        if (!AppSession.HasRole(UserRole.Chair))
        {
            MessageBox.Show("Only a signed-in chair can access this form.", "Access denied");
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
        reviewControl.ReviewerName = "Department Chair / Associate Director";
        reviewControl.Delivery = GetDeliveryDescription();
        reviewControl.AppealContext =
            $"Student appeal:\r\n{currentAppeal.AppealSummary}\r\n\r\n" +
            $"Resolution requested:\r\n{currentAppeal.ResolutionSought}\r\n\r\n" +
            $"Instructor response ({currentAppeal.InstructorReviewStatus}):\r\n{currentAppeal.InstructorResponse}";
        reviewControl.ResponseText = currentAppeal.ChairResponse;
        reviewControl.SelectedStatus = currentAppeal.ChairReviewStatus;
        reviewControl.SetSavedDocuments(
            currentAppeal.Attachments
                .Where(item => item.Stage == AppealStage.Chair.ToString())
                .Select(item => item.OriginalFileName));
    }

    private string GetDeliveryDescription()
    {
        if (!string.IsNullOrWhiteSpace(currentAppeal.AcademicTerm))
            return currentAppeal.AcademicTerm;

        return currentAppeal.OpenLearningStartDate.HasValue
            ? $"Open Learning - {currentAppeal.OpenLearningStartDate.Value:d}"
            : "Not specified";
    }

    private void ApplyPermissions()
    {
        reviewControl.EditingEnabled =
            AppSession.HasRole(UserRole.Chair) &&
            currentAppeal.CurrentStage == AppealStage.Chair;
    }

    private void SaveDraft()
    {
        if (!CanEdit() || !HasFile())
            return;

        try
        {
            CopyReviewToAppeal();
            SaveNewAttachments();
            AppealFileService.RecordActivity(currentAppeal, AppealStage.Chair, "Chair draft saved");
            AppealFileService.Save(currentFilePath, currentAppeal);
            MessageBox.Show("Chair draft saved.", "Draft saved");
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private void SubmitResponse()
    {
        if (!CanEdit() || !HasFile() || !ValidateReview())
            return;

        if (MessageBox.Show(
                "Submitting will lock the chair section and move the appeal to the dean stage. Continue?",
                "Submit chair response",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning) != DialogResult.Yes)
            return;

        try
        {
            CopyReviewToAppeal();
            SaveNewAttachments();
            AppealFileService.RecordActivity(currentAppeal, AppealStage.Chair, "Chair response submitted");
            currentAppeal.ChairSubmittedAt = DateTime.Now;
            currentAppeal.CurrentStage = AppealStage.Dean;
            AppealFileService.Save(currentFilePath, currentAppeal);
            ApplyPermissions();
            MessageBox.Show("The appeal is now ready for dean review.", "Response submitted");
            Close();
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private bool ValidateReview()
    {
        if (string.IsNullOrWhiteSpace(reviewControl.ResponseText))
        {
            MessageBox.Show("Enter the chair response before submitting.");
            return false;
        }

        if (string.IsNullOrWhiteSpace(reviewControl.SelectedStatus) ||
            reviewControl.SelectedStatus == "Select a status")
        {
            MessageBox.Show("Select a review status before submitting.");
            return false;
        }

        return true;
    }

    private void CopyReviewToAppeal()
    {
        currentAppeal.ChairResponse = reviewControl.ResponseText.Trim();
        currentAppeal.ChairReviewStatus = reviewControl.SelectedStatus;
    }

    private void SaveNewAttachments()
    {
        AppealFileService.AddAttachments(
            currentFilePath,
            currentAppeal,
            reviewControl.SelectedDocumentPaths,
            AppealStage.Chair);
    }

    private void OpenKeywordSearch()
    {
        string directory = Path.GetDirectoryName(currentFilePath)
            ?? AppealFileService.DefaultAppealsDirectory;
        new KeywordSearchForm(directory, "Chair").ShowDialog(this);
    }

    private bool CanEdit()
    {
        if (AppSession.HasRole(UserRole.Chair) &&
            currentAppeal.CurrentStage == AppealStage.Chair)
            return true;

        MessageBox.Show("This chair section is view-only.");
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
        MessageBox.Show($"The chair response could not be saved.\n\n{ex.Message}", "Appeal system error");
    }

    private void reviewControl_Load(object? sender, EventArgs e)
    {
    }
}
