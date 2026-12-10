using System.Text.Json;

namespace WinFormsApp1;

public sealed class KeywordSearchForm : Form
{
    private readonly string searchDirectory;
    private readonly string reviewerRole;
    private readonly TextBox keywordTextBox = new();
    private readonly Button searchButton = new();
    private readonly DataGridView resultsGrid = new();

    public KeywordSearchForm(string searchDirectory, string reviewerRole)
    {
        this.searchDirectory = searchDirectory;
        this.reviewerRole = reviewerRole;

        Text = $"Keyword Search - {reviewerRole}";
        StartPosition = FormStartPosition.CenterParent;
        MinimumSize = new Size(850, 500);
        ClientSize = new Size(1000, 620);
        Font = new Font("Segoe UI", 10F);

        BuildLayout();
    }

    private void BuildLayout()
    {
        Panel searchPanel = new() { Dock = DockStyle.Top, Height = 64, Padding = new Padding(12) };

        keywordTextBox.PlaceholderText = "Enter a keyword or phrase";
        keywordTextBox.Dock = DockStyle.Fill;

        searchButton.Text = "Search all cases";
        searchButton.Dock = DockStyle.Right;
        searchButton.Width = 170;
        searchButton.Click += SearchButton_Click;

        searchPanel.Controls.Add(keywordTextBox);
        searchPanel.Controls.Add(searchButton);

        resultsGrid.Dock = DockStyle.Fill;
        resultsGrid.ReadOnly = true;
        resultsGrid.AllowUserToAddRows = false;
        resultsGrid.AllowUserToDeleteRows = false;
        resultsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        resultsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

        Controls.Add(resultsGrid);
        Controls.Add(searchPanel);
        AcceptButton = searchButton;
    }

    private async void SearchButton_Click(object? sender, EventArgs e)
    {
        string keyword = keywordTextBox.Text.Trim();

        if (keyword.Length == 0)
        {
            MessageBox.Show("Enter a keyword to search for.");
            return;
        }

        searchButton.Enabled = false;

        try
        {
            string json = await PythonRunner.RunAsync(
                "script.py",
                searchDirectory,
                keyword,
                reviewerRole);

            List<SearchResult> results = JsonSerializer.Deserialize<List<SearchResult>>(
                json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new();

            resultsGrid.DataSource = results;

            MessageBox.Show(
                results.Count == 0
                    ? "No matching instances were found."
                    : $"Found {results.Count} matching instance(s).",
                "Keyword search",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"The Python search could not be completed.\n\n{ex.Message}",
                "Search error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            searchButton.Enabled = true;
        }
    }

    private sealed class SearchResult
    {
        public string CaseId { get; set; } = string.Empty;
        public string Student { get; set; } = string.Empty;
        public string File { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string Snippet { get; set; } = string.Empty;
    }
}
