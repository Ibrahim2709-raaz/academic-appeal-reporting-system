namespace WinFormsApp1;

public sealed class AdministrationDashboardForm : Form
{
    private readonly DataGridView casesGrid = new();
    private readonly Label summaryLabel = new();
    private string selectedDirectory = AppealFileService.DefaultAppealsDirectory;

    public AdministrationDashboardForm()
    {
        Text = "Appeal Administration Dashboard";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(900, 560);
        ClientSize = new Size(1100, 680);
        Font = new Font("Segoe UI", 10F);
        BackColor = Color.FromArgb(245, 247, 250);

        BuildLayout();
        Shown += AdministrationDashboardForm_Shown;
    }

    private void AdministrationDashboardForm_Shown(object? sender, EventArgs e)
    {
        if (!AppSession.HasRole(UserRole.Administrator))
        {
            MessageBox.Show("Only a signed-in administrator can access the dashboard.", "Access denied");
            Close();
            return;
        }

        LoadCases();
    }

    private void BuildLayout()
    {
        ToolStrip toolStrip = new();
        ToolStripButton chooseFolderButton = new("Choose folder");
        ToolStripButton refreshButton = new("Refresh");
        chooseFolderButton.Click += ChooseFolderButton_Click;
        refreshButton.Click += (_, _) => LoadCases();
        toolStrip.Items.Add(chooseFolderButton);
        toolStrip.Items.Add(refreshButton);

        summaryLabel.Dock = DockStyle.Top;
        summaryLabel.Height = 48;
        summaryLabel.Padding = new Padding(12, 8, 12, 8);
        summaryLabel.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);

        casesGrid.Dock = DockStyle.Fill;
        casesGrid.ReadOnly = true;
        casesGrid.AllowUserToAddRows = false;
        casesGrid.AllowUserToDeleteRows = false;
        casesGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        casesGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        casesGrid.BackgroundColor = Color.White;
        casesGrid.RowPrePaint += CasesGrid_RowPrePaint;

        Controls.Add(casesGrid);
        Controls.Add(summaryLabel);
        Controls.Add(toolStrip);
    }

    private void ChooseFolderButton_Click(object? sender, EventArgs e)
    {
        using FolderBrowserDialog dialog = new()
        {
            Description = "Choose the directory containing appeal JSON files",
            SelectedPath = selectedDirectory,
            ShowNewFolderButton = true
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        selectedDirectory = dialog.SelectedPath;
        LoadCases();
    }

    private void LoadCases()
    {
        Directory.CreateDirectory(selectedDirectory);

        List<DashboardRow> rows = new();

        foreach (string filePath in AppealFileService.GetAppealFiles(selectedDirectory))
        {
            try
            {
                AppealCase appeal = AppealFileService.Load(filePath);
                rows.Add(new DashboardRow(
                    appeal.CaseId,
                    appeal.StudentName,
                    $"{appeal.CourseNumber} {appeal.CourseTitle}".Trim(),
                    appeal.CurrentStage.ToString(),
                    appeal.CreatedAt,
                    appeal.LastUpdatedAt,
                    Path.GetFileName(filePath)));
            }
            catch
            {
                rows.Add(new DashboardRow(
                    "Invalid",
                    "Could not read file",
                    string.Empty,
                    "Error",
                    DateTime.MinValue,
                    DateTime.MinValue,
                    Path.GetFileName(filePath)));
            }
        }

        casesGrid.DataSource = rows;

        string stageSummary = string.Join(
            "   |   ",
            rows.Where(row => row.Stage != "Error")
                .GroupBy(row => row.Stage)
                .OrderBy(group => group.Key)
                .Select(group => $"{group.Key}: {group.Count()}"));

        summaryLabel.Text = $"Folder: {selectedDirectory}\nTotal cases: {rows.Count}" +
                            (string.IsNullOrWhiteSpace(stageSummary) ? string.Empty : $"   |   {stageSummary}");
    }

    private void CasesGrid_RowPrePaint(object? sender, DataGridViewRowPrePaintEventArgs e)
    {
        string stage = casesGrid.Rows[e.RowIndex].Cells[nameof(DashboardRow.Stage)].Value?.ToString() ?? string.Empty;

        casesGrid.Rows[e.RowIndex].DefaultCellStyle.BackColor = stage switch
        {
            "Completed" => Color.Honeydew,
            "Error" => Color.MistyRose,
            "Dean" => Color.LemonChiffon,
            _ => Color.White
        };
    }

    private sealed record DashboardRow(
        string CaseId,
        string Student,
        string Course,
        string Stage,
        DateTime Created,
        DateTime LastUpdated,
        string File);
}
