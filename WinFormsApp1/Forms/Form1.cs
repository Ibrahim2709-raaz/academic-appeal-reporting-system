using System.Net.Mail;

namespace WinFormsApp1;

public partial class Form1 : Form
{
    private AppealCase currentAppeal = new();
    private string? currentFilePath;

    public Form1()
    {
        InitializeComponent();

        if (AppSession.CurrentUser?.Role == UserRole.Student)
            currentAppeal.StudentUsername = AppSession.CurrentUser.Username;
    }

    public Form1(string filePath)
        : this()
    {
        currentAppeal = AppealFileService.Load(filePath);
        currentFilePath = filePath;
        DisplayAppealInControls();
    }

    private void Form1_Load(object? sender, EventArgs e)
    {
        if (!AppSession.HasRole(UserRole.Student))
        {
            MessageBox.Show("Only a signed-in student can access the student form.", "Access denied");
            BeginInvoke(Close);
            return;
        }

        Directory.CreateDirectory(AppealFileService.DefaultAppealsDirectory);

        if (termComboBox.Items.Count > 0 && termComboBox.SelectedIndex < 0)
            termComboBox.SelectedIndex = 0;

        ApplyStagePermissions();
        UpdateStatus();
    }

    private void btnSave_Click(object? sender, EventArgs e)
    {
        if (currentAppeal.CurrentStage != AppealStage.Student)
        {
            MessageBox.Show(
                "The student section has already been submitted and is view-only.",
                "Section locked",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        CopyControlsToAppeal();

        if (string.IsNullOrWhiteSpace(currentFilePath))
        {
            using SaveFileDialog dialog = new()
            {
                Title = "Save appeal",
                InitialDirectory = AppealFileService.DefaultAppealsDirectory,
                Filter = "Appeal files (*.json)|*.json",
                DefaultExt = "json",
                AddExtension = true,
                FileName = $"Appeal-{currentAppeal.CaseId}.json"
            };

            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;

            currentFilePath = dialog.FileName;
        }

        try
        {
            AppealFileService.Save(currentFilePath, currentAppeal);
            UpdateStatus();

            MessageBox.Show(
                "Appeal saved successfully.",
                "Saved",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            ShowError("The appeal could not be saved.", ex);
        }
    }

    private void btnOpen_Click(object? sender, EventArgs e)
    {
        using OpenFileDialog dialog = new()
        {
            Title = "Open appeal",
            InitialDirectory = AppealFileService.DefaultAppealsDirectory,
            Filter = "Appeal files (*.json)|*.json",
            CheckFileExists = true,
            Multiselect = false
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            AppealCase loadedAppeal = AppealFileService.Load(dialog.FileName);

            if (string.IsNullOrWhiteSpace(loadedAppeal.StudentUsername))
            {
                loadedAppeal.StudentUsername = AppSession.CurrentUser!.Username;
                AppealFileService.Save(dialog.FileName, loadedAppeal);
            }

            if (!AppealAccess.CanOpen(AppSession.CurrentUser!, loadedAppeal))
            {
                MessageBox.Show("This appeal belongs to another student account.", "Access denied");
                return;
            }

            currentAppeal = loadedAppeal;
            currentFilePath = dialog.FileName;

            DisplayAppealInControls();
            ApplyStagePermissions();
            UpdateStatus();
        }
        catch (Exception ex)
        {
            ShowError("The appeal could not be opened.", ex);
        }
    }

    private void btnNew_Click(object? sender, EventArgs e)
    {
        if (HasEnteredData())
        {
            DialogResult answer = MessageBox.Show(
                "Start a new appeal? Any unsaved changes on this form will be lost.",
                "New appeal",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (answer != DialogResult.Yes)
                return;
        }

        currentAppeal = new AppealCase();
        currentAppeal.StudentUsername = AppSession.CurrentUser?.Username ?? string.Empty;
        currentFilePath = null;

        DisplayAppealInControls();
        ApplyStagePermissions();
        UpdateStatus();
        txtFullName.Focus();
    }

    private void btnSubmit_Click(object? sender, EventArgs e)
    {
        if (currentAppeal.CurrentStage != AppealStage.Student)
        {
            MessageBox.Show(
                "This section has already been submitted.",
                "Section locked",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        CopyControlsToAppeal();

        if (!ValidateStudentSection())
            return;

        if (string.IsNullOrWhiteSpace(currentFilePath))
        {
            MessageBox.Show(
                "Save the appeal before submitting it.",
                "Save required",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        DialogResult answer = MessageBox.Show(
            "Submitting will permanently lock the student section and move the appeal to the instructor stage. Continue?",
            "Submit appeal",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

        if (answer != DialogResult.Yes)
            return;

        try
        {
            AppealFileService.RecordActivity(
                currentAppeal,
                AppealStage.Student,
                "Student section submitted");

            currentAppeal.StudentSubmittedAt = DateTime.Now;
            currentAppeal.AssignedInstructorUsername = "instructor1";
            currentAppeal.CurrentStage = AppealStage.Instructor;

            AppealFileService.Save(currentFilePath, currentAppeal);
            ApplyStagePermissions();
            UpdateStatus();

            MessageBox.Show(
                "The student section is locked. The appeal is now ready for instructor review.",
                "Appeal submitted",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            ShowError("The appeal could not be submitted.", ex);
        }
    }

    private bool ValidateStudentSection()
    {
        errorProvider.Clear();
        Control? firstInvalidControl = null;

        RequireText(txtFullName, "Full name is required.", ref firstInvalidControl);
        RequireText(txtStudentId, "Student ID is required.", ref firstInvalidControl);
        RequireText(txtEmail, "Email address is required.", ref firstInvalidControl);
        RequireText(txtCourseCode, "Course code is required.", ref firstInvalidControl);
        RequireText(txtCourseTitle, "Course title is required.", ref firstInvalidControl);
        RequireText(txtInstructor, "Instructor name is required.", ref firstInvalidControl);
        RequireText(txtAppealSummary, "Appeal summary is required.", ref firstInvalidControl);
        RequireText(txtResolution, "Requested resolution is required.", ref firstInvalidControl);

        if (!string.IsNullOrWhiteSpace(txtEmail.Text) &&
            !MailAddress.TryCreate(txtEmail.Text.Trim(), out _))
        {
            errorProvider.SetError(txtEmail, "Enter a valid email address.");
            firstInvalidControl ??= txtEmail;
        }

        if (termOptionRadio.Checked && termComboBox.SelectedIndex < 0)
        {
            errorProvider.SetError(termComboBox, "Select an academic term.");
            firstInvalidControl ??= termComboBox;
        }

        if (firstInvalidControl is null)
            return true;

        firstInvalidControl.Focus();

        MessageBox.Show(
            "Complete the required fields before submitting.",
            "Missing information",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning);

        return false;
    }

    private void RequireText(TextBox control, string message, ref Control? firstInvalidControl)
    {
        if (!string.IsNullOrWhiteSpace(control.Text))
            return;

        errorProvider.SetError(control, message);
        firstInvalidControl ??= control;
    }

    private void CopyControlsToAppeal()
    {
        currentAppeal.StudentName = txtFullName.Text.Trim();
        currentAppeal.StudentId = txtStudentId.Text.Trim();
        currentAppeal.StudentEmail = txtEmail.Text.Trim();
        currentAppeal.StudentPhone = txtPhone.Text.Trim();
        currentAppeal.CourseNumber = txtCourseCode.Text.Trim();
        currentAppeal.CourseTitle = txtCourseTitle.Text.Trim();
        currentAppeal.InstructorName = txtInstructor.Text.Trim();
        currentAppeal.AppealSummary = txtAppealSummary.Text.Trim();
        currentAppeal.ResolutionSought = txtResolution.Text.Trim();

        if (termOptionRadio.Checked)
        {
            currentAppeal.AcademicTerm = termComboBox.SelectedItem?.ToString() ?? string.Empty;
            currentAppeal.OpenLearningStartDate = null;
        }
        else
        {
            currentAppeal.AcademicTerm = string.Empty;
            currentAppeal.OpenLearningStartDate = startDatePicker.Value.Date;
        }
    }

    private void DisplayAppealInControls()
    {
        txtFullName.Text = currentAppeal.StudentName;
        txtStudentId.Text = currentAppeal.StudentId;
        txtEmail.Text = currentAppeal.StudentEmail;
        txtPhone.Text = currentAppeal.StudentPhone;
        txtCourseCode.Text = currentAppeal.CourseNumber;
        txtCourseTitle.Text = currentAppeal.CourseTitle;
        txtInstructor.Text = currentAppeal.InstructorName;
        txtAppealSummary.Text = currentAppeal.AppealSummary;
        txtResolution.Text = currentAppeal.ResolutionSought;

        if (!string.IsNullOrWhiteSpace(currentAppeal.AcademicTerm))
        {
            termOptionRadio.Checked = true;
            termComboBox.SelectedItem = currentAppeal.AcademicTerm;
        }
        else if (currentAppeal.OpenLearningStartDate.HasValue)
        {
            startDateOptionRadio.Checked = true;
            startDatePicker.Value = currentAppeal.OpenLearningStartDate.Value;
        }
        else
        {
            termOptionRadio.Checked = true;
            termComboBox.SelectedIndex = 0;
        }

        errorProvider.Clear();
    }

    private void ApplyStagePermissions()
    {
        bool canEdit =
            AppSession.HasRole(UserRole.Student) &&
            currentAppeal.CurrentStage == AppealStage.Student &&
            string.Equals(
                currentAppeal.StudentUsername,
                AppSession.CurrentUser?.Username,
                StringComparison.OrdinalIgnoreCase);

        foreach (TextBox control in new[]
                 {
                     txtFullName, txtStudentId, txtEmail, txtPhone,
                     txtCourseCode, txtCourseTitle, txtInstructor,
                     txtAppealSummary, txtResolution
                 })
        {
            control.ReadOnly = !canEdit;
            control.BackColor = canEdit ? Color.White : Color.FromArgb(242, 244, 247);
        }

        termOptionRadio.Enabled = canEdit;
        startDateOptionRadio.Enabled = canEdit;
        termComboBox.Enabled = canEdit && termOptionRadio.Checked;
        startDatePicker.Enabled = canEdit && startDateOptionRadio.Checked;
        btnSave.Enabled = canEdit;
        btnSubmit.Enabled = canEdit;
        btnOpen.Enabled = true;
        btnNew.Enabled = true;
    }

    private void termOptionRadio_CheckedChanged(object? sender, EventArgs e)
    {
        bool canEdit = currentAppeal.CurrentStage == AppealStage.Student;
        termComboBox.Enabled = canEdit && termOptionRadio.Checked;
    }

    private void startDateOptionRadio_CheckedChanged(object? sender, EventArgs e)
    {
        bool canEdit = currentAppeal.CurrentStage == AppealStage.Student;
        startDatePicker.Enabled = canEdit && startDateOptionRadio.Checked;
    }

    private bool HasEnteredData()
    {
        return new[]
        {
            txtFullName.Text, txtStudentId.Text, txtEmail.Text, txtPhone.Text,
            txtCourseCode.Text, txtCourseTitle.Text, txtInstructor.Text,
            txtAppealSummary.Text, txtResolution.Text
        }.Any(value => !string.IsNullOrWhiteSpace(value));
    }

    private void UpdateStatus()
    {
        statusLabel.Text =
            $"Case {currentAppeal.CaseId}  |  Stage: {currentAppeal.CurrentStage}";

        fileLabel.Text = string.IsNullOrWhiteSpace(currentFilePath)
            ? "Not saved"
            : Path.GetFileName(currentFilePath);
    }

    private void ShowError(string message, Exception exception)
    {
        MessageBox.Show(
            $"{message}\n\n{exception.Message}",
            "Appeal system error",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
    }
}
