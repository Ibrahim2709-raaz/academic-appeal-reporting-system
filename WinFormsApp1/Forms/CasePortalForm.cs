namespace WinFormsApp1;

public sealed class CasePortalForm : Form
{
    private readonly UserAccount currentUser;

    public CasePortalForm()
    {
        currentUser = AppSession.CurrentUser
            ?? throw new InvalidOperationException("A signed-in user is required.");

        Text = "Academic Appeal Reporting System";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(650, 460);
        ClientSize = new Size(720, 500);
        BackColor = Color.FromArgb(245, 247, 250);
        Font = new Font("Segoe UI", 10F);

        BuildLayout();
    }

    private void BuildLayout()
    {
        TableLayoutPanel layout = new()
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(34),
            ColumnCount = 1,
            RowCount = 8
        };

        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 66F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        Label title = new()
        {
            Text = "Academic Appeal Reporting System",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI Semibold", 21F, FontStyle.Bold),
            ForeColor = Color.FromArgb(28, 39, 58),
            TextAlign = ContentAlignment.MiddleLeft
        };

        Label signedInLabel = new()
        {
            Text = $"Signed in as {currentUser.DisplayName} ({currentUser.Role})",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold),
            ForeColor = Color.FromArgb(37, 99, 235)
        };

        Label descriptionLabel = new()
        {
            Text = GetRoleDescription(currentUser.Role),
            Dock = DockStyle.Fill,
            ForeColor = Color.FromArgb(90, 102, 120)
        };

        Button newAppealButton = CreateButton(
            "Create new student appeal",
            Color.FromArgb(37, 99, 235),
            Color.White);
        newAppealButton.Visible = currentUser.Role == UserRole.Student;
        newAppealButton.Click += (_, _) => new Form1().Show(this);

        Button openAppealButton = CreateButton(
            "Open an existing appeal",
            Color.White,
            Color.FromArgb(31, 41, 55));
        openAppealButton.Visible = currentUser.Role != UserRole.Administrator;
        openAppealButton.Click += OpenAppealButton_Click;

        Button dashboardButton = CreateButton(
            "Open administration dashboard",
            Color.White,
            Color.FromArgb(31, 41, 55));
        dashboardButton.Visible = currentUser.Role == UserRole.Administrator;
        dashboardButton.Click += (_, _) => new AdministrationDashboardForm().Show(this);

        Button signOutButton = CreateButton(
            "Sign out",
            Color.FromArgb(229, 231, 235),
            Color.FromArgb(31, 41, 55));
        signOutButton.Click += (_, _) =>
        {
            AppSession.SignOut();
            Close();
        };

        layout.Controls.Add(title, 0, 0);
        layout.Controls.Add(signedInLabel, 0, 1);
        layout.Controls.Add(descriptionLabel, 0, 2);
        layout.Controls.Add(newAppealButton, 0, 3);
        layout.Controls.Add(openAppealButton, 0, 4);
        layout.Controls.Add(dashboardButton, 0, 5);
        layout.Controls.Add(signOutButton, 0, 6);

        Controls.Add(layout);
    }

    private void OpenAppealButton_Click(object? sender, EventArgs e)
    {
        Directory.CreateDirectory(AppealFileService.DefaultAppealsDirectory);

        using OpenFileDialog dialog = new()
        {
            Title = $"Open appeal as {currentUser.Role}",
            InitialDirectory = AppealFileService.DefaultAppealsDirectory,
            Filter = "Appeal files (*.json)|*.json",
            CheckFileExists = true
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            AppealCase appeal = AppealFileService.Load(dialog.FileName);
            ApplyLegacyOwnership(appeal, dialog.FileName);

            if (!AppealAccess.CanOpen(currentUser, appeal))
            {
                MessageBox.Show(
                    "This case is not assigned to your account or has not reached your stage.",
                    "Access denied",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            Form form = currentUser.Role switch
            {
                UserRole.Student => new Form1(dialog.FileName),
                UserRole.Instructor => new InstructorReviewForm(appeal, dialog.FileName),
                UserRole.Chair => new ChairReviewForm(appeal, dialog.FileName),
                UserRole.Dean => new DeanReviewForm(appeal, dialog.FileName),
                _ => throw new InvalidOperationException("Unsupported role.")
            };

            form.Show(this);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"The appeal could not be opened.\n\n{ex.Message}",
                "Open error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void ApplyLegacyOwnership(AppealCase appeal, string filePath)
    {
        bool changed = false;

        if (currentUser.Role == UserRole.Student &&
            string.IsNullOrWhiteSpace(appeal.StudentUsername))
        {
            appeal.StudentUsername = currentUser.Username;
            changed = true;
        }

        if (currentUser.Role == UserRole.Instructor &&
            appeal.CurrentStage == AppealStage.Instructor &&
            string.IsNullOrWhiteSpace(appeal.AssignedInstructorUsername))
        {
            appeal.AssignedInstructorUsername = currentUser.Username;
            changed = true;
        }

        if (changed)
        {
            AppealFileService.RecordActivity(
                appeal,
                appeal.CurrentStage,
                $"Legacy case assigned to {currentUser.Username}");
            AppealFileService.Save(filePath, appeal);
        }
    }

    private static string GetRoleDescription(UserRole role)
    {
        return role switch
        {
            UserRole.Student => "Create a new appeal or reopen one of your existing cases.",
            UserRole.Instructor => "Open cases assigned to you that have reached the instructor stage.",
            UserRole.Chair => "Open cases that have reached the chair stage and search prior case text.",
            UserRole.Dean => "Open cases that have reached the dean stage and search prior case text.",
            UserRole.Administrator => "Monitor every appeal and its current stage.",
            _ => string.Empty
        };
    }

    private static Button CreateButton(string text, Color backColor, Color foreColor)
    {
        return new Button
        {
            Text = text,
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 5, 0, 5),
            BackColor = backColor,
            ForeColor = foreColor,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
    }
}
