namespace WinFormsApp1;

public sealed class LoginForm : Form
{
    private readonly TextBox usernameTextBox = new();
    private readonly TextBox passwordTextBox = new();
    private readonly Label errorLabel = new();

    public LoginForm()
    {
        Text = "Academic Appeal System - Sign In";
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(520, 430);
        BackColor = Color.FromArgb(245, 247, 250);
        Font = new Font("Segoe UI", 10F);

        BuildLayout();
        AuthenticationService.EnsureDemoAccountsExist();
    }

    private void BuildLayout()
    {
        TableLayoutPanel layout = new()
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(42, 30, 42, 30),
            ColumnCount = 1,
            RowCount = 8
        };

        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        Label titleLabel = new()
        {
            Text = "Academic Appeal Sign In",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold),
            ForeColor = Color.FromArgb(28, 39, 58),
            TextAlign = ContentAlignment.MiddleLeft
        };

        usernameTextBox.Dock = DockStyle.Fill;
        usernameTextBox.PlaceholderText = "Username";

        passwordTextBox.Dock = DockStyle.Fill;
        passwordTextBox.PlaceholderText = "Password";
        passwordTextBox.UseSystemPasswordChar = true;

        errorLabel.Dock = DockStyle.Fill;
        errorLabel.ForeColor = Color.Firebrick;
        errorLabel.TextAlign = ContentAlignment.MiddleLeft;

        Button loginButton = new()
        {
            Text = "Sign in",
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(37, 99, 235),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold)
        };
        loginButton.Click += LoginButton_Click;

        Label demoLabel = new()
        {
            Text = "Use the demonstration credentials supplied with the project.",
            Dock = DockStyle.Fill,
            ForeColor = Color.FromArgb(90, 102, 120),
            TextAlign = ContentAlignment.TopLeft
        };

        layout.Controls.Add(titleLabel, 0, 0);
        layout.Controls.Add(new Label { Text = "Username", Dock = DockStyle.Fill, TextAlign = ContentAlignment.BottomLeft }, 0, 1);
        layout.Controls.Add(usernameTextBox, 0, 2);
        layout.Controls.Add(new Label { Text = "Password", Dock = DockStyle.Fill, TextAlign = ContentAlignment.BottomLeft }, 0, 3);
        layout.Controls.Add(passwordTextBox, 0, 4);
        layout.Controls.Add(loginButton, 0, 5);
        layout.Controls.Add(errorLabel, 0, 6);
        layout.Controls.Add(demoLabel, 0, 7);

        Controls.Add(layout);
        AcceptButton = loginButton;
    }

    private void LoginButton_Click(object? sender, EventArgs e)
    {
        bool authenticated = AuthenticationService.TryAuthenticate(
            usernameTextBox.Text,
            passwordTextBox.Text,
            out UserAccount? account,
            out string errorMessage);

        if (!authenticated || account is null)
        {
            errorLabel.Text = errorMessage;
            passwordTextBox.Clear();
            passwordTextBox.Focus();
            return;
        }

        AppSession.SignIn(account);
        errorLabel.Text = string.Empty;
        Hide();

        CasePortalForm portal = new();
        portal.FormClosed += (_, _) =>
        {
            if (AppSession.IsAuthenticated)
            {
                Close();
                return;
            }

            passwordTextBox.Clear();
            Show();
            Activate();
        };
        portal.Show();
    }
}
