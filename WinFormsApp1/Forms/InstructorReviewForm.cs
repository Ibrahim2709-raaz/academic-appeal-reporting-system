namespace WinFormsApp1
{
    public partial class InstructorReviewForm : Form
    {
        private readonly AppealCase currentAppeal;
        private readonly string currentFilePath;

        // This allows the Visual Studio Designer to open the form.
        public InstructorReviewForm()
            : this(new AppealCase(), string.Empty)
        {
        }

        // Use this constructor for a real appeal.
        public InstructorReviewForm(
            AppealCase appeal,
            string filePath)
        {
            InitializeComponent();

            currentAppeal = appeal
                ?? throw new ArgumentNullException(nameof(appeal));

            currentFilePath = filePath;

            reviewControl.PrimaryActionRequested +=
                ReviewControl_PrimaryActionRequested;

            reviewControl.SaveDraftRequested +=
                ReviewControl_SaveDraftRequested;

            reviewControl.KeywordSearchVisible = false;
        }

        private void InstructorReviewForm_Load(
            object sender,
            EventArgs e)
        {
            if (!AppSession.HasRole(UserRole.Instructor))
            {
                MessageBox.Show("Only a signed-in instructor can access this form.", "Access denied");
                BeginInvoke(Close);
                return;
            }

            DisplayAppeal();
            ApplyPermissions();
        }

        private void DisplayAppeal()
        {
            reviewControl.StudentName =
                currentAppeal.StudentName;

            reviewControl.StudentId =
                currentAppeal.StudentId;

            reviewControl.Course =
                $"{currentAppeal.CourseNumber} - " +
                currentAppeal.CourseTitle;

            reviewControl.ReviewerName =
                currentAppeal.InstructorName;

            reviewControl.Delivery =
                GetDeliveryDescription();

            reviewControl.AppealContext =
                $"Appeal summary:\r\n" +
                $"{currentAppeal.AppealSummary}\r\n\r\n" +
                $"Resolution requested:\r\n" +
                currentAppeal.ResolutionSought;

            reviewControl.ResponseText =
                currentAppeal.InstructorResponse;

            reviewControl.SelectedStatus =
                currentAppeal.InstructorReviewStatus;

            reviewControl.SetSavedDocuments(
                currentAppeal.Attachments
                    .Where(item => item.Stage == AppealStage.Instructor.ToString())
                    .Select(item => item.OriginalFileName));
        }

        private string GetDeliveryDescription()
        {
            if (!string.IsNullOrWhiteSpace(
                    currentAppeal.AcademicTerm))
            {
                return currentAppeal.AcademicTerm;
            }

            if (currentAppeal.OpenLearningStartDate.HasValue)
            {
                return "Open Learning - " +
                    currentAppeal.OpenLearningStartDate.Value
                        .ToShortDateString();
            }

            return "Not specified";
        }

        private void ApplyPermissions()
        {
            bool canEdit =
                AppSession.HasRole(UserRole.Instructor) &&
                currentAppeal.CurrentStage == AppealStage.Instructor &&
                string.Equals(
                    currentAppeal.AssignedInstructorUsername,
                    AppSession.CurrentUser?.Username,
                    StringComparison.OrdinalIgnoreCase);

            reviewControl.EditingEnabled = canEdit;

            if (!canEdit &&
                !string.IsNullOrWhiteSpace(currentFilePath))
            {
                MessageBox.Show(
                    "This appeal is not currently at the " +
                    "instructor stage. It can only be viewed.",
                    "View only",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private void ReviewControl_SaveDraftRequested(
            object? sender,
            EventArgs e)
        {
            SaveDraft();
        }

        private void ReviewControl_PrimaryActionRequested(
            object? sender,
            EventArgs e)
        {
            SubmitResponse();
        }

        private void SaveDraft()
        {
            if (currentAppeal.CurrentStage !=
                AppealStage.Instructor)
            {
                MessageBox.Show(
                    "This instructor section is locked.");

                return;
            }

            if (string.IsNullOrWhiteSpace(currentFilePath))
            {
                MessageBox.Show(
                    "No appeal file is associated with this form.");

                return;
            }

            try
            {
                CopyReviewToAppeal();

                SaveNewAttachments();

                AppealFileService.RecordActivity(
                    currentAppeal,
                    AppealStage.Instructor,
                    "Instructor draft saved");

                AppealFileService.Save(
                    currentFilePath,
                    currentAppeal);

                MessageBox.Show(
                    "Instructor draft saved.",
                    "Draft saved",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                ShowError(
                    "The draft could not be saved.",
                    ex);
            }
        }

        private void SubmitResponse()
        {
            if (currentAppeal.CurrentStage !=
                AppealStage.Instructor)
            {
                MessageBox.Show(
                    "This appeal is not currently available " +
                    "for instructor review.");

                return;
            }

            if (string.IsNullOrWhiteSpace(
                    reviewControl.ResponseText))
            {
                MessageBox.Show(
                    "Please enter the instructor response.");

                return;
            }

            if (string.IsNullOrWhiteSpace(
                    reviewControl.SelectedStatus) ||
                reviewControl.SelectedStatus ==
                    "Select a status")
            {
                MessageBox.Show(
                    "Please select a review status.");

                return;
            }

            if (string.IsNullOrWhiteSpace(currentFilePath))
            {
                MessageBox.Show(
                    "No appeal file is associated with this form.");

                return;
            }

            DialogResult answer = MessageBox.Show(
                "Submitting will lock the instructor section " +
                "and move the appeal to the chair stage. Continue?",
                "Submit instructor response",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (answer != DialogResult.Yes)
                return;

            try
            {
                CopyReviewToAppeal();

                SaveNewAttachments();

                AppealFileService.RecordActivity(
                    currentAppeal,
                    AppealStage.Instructor,
                    "Instructor response submitted");

                currentAppeal.InstructorSubmittedAt =
                    DateTime.Now;

                currentAppeal.CurrentStage =
                    AppealStage.Chair;

                AppealFileService.Save(
                    currentFilePath,
                    currentAppeal);

                ApplyPermissions();

                MessageBox.Show(
                    "The instructor response was submitted. " +
                    "The appeal is now ready for chair review.",
                    "Response submitted",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                Close();
            }
            catch (Exception ex)
            {
                ShowError(
                    "The response could not be submitted.",
                    ex);
            }
        }

        private void CopyReviewToAppeal()
        {
            currentAppeal.InstructorResponse =
                reviewControl.ResponseText.Trim();

            currentAppeal.InstructorReviewStatus =
                reviewControl.SelectedStatus;
        }

        private void SaveNewAttachments()
        {
            AppealFileService.AddAttachments(
                currentFilePath,
                currentAppeal,
                reviewControl.SelectedDocumentPaths,
                AppealStage.Instructor);
        }

        private void ShowError(
            string message,
            Exception exception)
        {
            MessageBox.Show(
                $"{message}\n\n{exception.Message}",
                "Appeal system error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        // Your Designer currently connects the control's Load
        // event to this method. It can remain empty.
        private void reviewControl_Load(
            object sender,
            EventArgs e)
        {
        }
    }
}
