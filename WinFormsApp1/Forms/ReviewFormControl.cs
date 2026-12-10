using System.ComponentModel;

namespace WinFormsApp1
{
    public partial class ReviewFormControl : UserControl
    {
        private readonly List<string> selectedDocumentPaths = new();

        public ReviewFormControl()
        {
            InitializeComponent();

            saveDraftButton.Click += saveDraftButton_Click;
        }

        [Category("Appeal Review")]
        [DesignerSerializationVisibility(
            DesignerSerializationVisibility.Visible)]
        public string StepText
        {
            get => stepLabel.Text;
            set => stepLabel.Text = value;
        }

        [Category("Appeal Review")]
        [DesignerSerializationVisibility(
            DesignerSerializationVisibility.Visible)]
        public string RoleTitle
        {
            get => roleTitleLabel.Text;
            set => roleTitleLabel.Text = value;
        }

        [Category("Appeal Review")]
        [DesignerSerializationVisibility(
            DesignerSerializationVisibility.Visible)]
        public string GuidanceText
        {
            get => guidanceLabel.Text;
            set => guidanceLabel.Text = value;
        }

        [Category("Appeal Review")]
        [DesignerSerializationVisibility(
            DesignerSerializationVisibility.Visible)]
        public string ResponseTitle
        {
            get => responseHeadingLabel.Text;
            set => responseHeadingLabel.Text = value;
        }

        [Category("Appeal Review")]
        [DesignerSerializationVisibility(
            DesignerSerializationVisibility.Visible)]
        public string ActionText
        {
            get => primaryButton.Text;
            set => primaryButton.Text = value;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string StudentName
        {
            get => studentNameTextBox.Text;
            set => studentNameTextBox.Text = value;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string StudentId
        {
            get => studentIdTextBox.Text;
            set => studentIdTextBox.Text = value;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Course
        {
            get => courseTextBox.Text;
            set => courseTextBox.Text = value;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string ReviewerName
        {
            get => instructorTextBox.Text;
            set => instructorTextBox.Text = value;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Delivery
        {
            get => deliveryTextBox.Text;
            set => deliveryTextBox.Text = value;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string AppealContext
        {
            get => appealContextTextBox.Text;
            set => appealContextTextBox.Text = value;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string ResponseText
        {
            get => responseTextBox.Text;
            set => responseTextBox.Text = value;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string SelectedStatus
        {
            get => statusComboBox.SelectedItem?.ToString()
                   ?? string.Empty;

            set
            {
                int index = statusComboBox.FindStringExact(value);

                statusComboBox.SelectedIndex =
                    index >= 0 ? index : 0;
            }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool EditingEnabled
        {
            get => !responseTextBox.ReadOnly;

            set
            {
                responseTextBox.ReadOnly = !value;
                statusComboBox.Enabled = value;
                addFileButton.Enabled = value;
                primaryButton.Enabled = value;
                saveDraftButton.Enabled = value;

                responseTextBox.BackColor = value
                    ? Color.White
                    : Color.FromArgb(249, 250, 251);
            }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public IReadOnlyList<string> SelectedDocumentPaths =>
            selectedDocumentPaths.AsReadOnly();

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool KeywordSearchVisible
        {
            get => keywordSearchButton.Visible;
            set => keywordSearchButton.Visible = value;
        }

        public event EventHandler? PrimaryActionRequested;
        public event EventHandler? SaveDraftRequested;
        public event EventHandler? KeywordSearchRequested;

        private void primaryButton_Click(
            object sender,
            EventArgs e)
        {
            PrimaryActionRequested?.Invoke(
                this,
                EventArgs.Empty);
        }

        private void saveDraftButton_Click(
            object? sender,
            EventArgs e)
        {
            SaveDraftRequested?.Invoke(
                this,
                EventArgs.Empty);
        }

        private void keywordSearchButton_Click(object? sender, EventArgs e)
        {
            KeywordSearchRequested?.Invoke(this, EventArgs.Empty);
        }

        public void SetSavedDocuments(IEnumerable<string> fileNames)
        {
            documentsListBox.Items.Clear();

            foreach (string fileName in fileNames)
                documentsListBox.Items.Add(fileName);
        }

        private void addFileButton_Click(
            object sender,
            EventArgs e)
        {
            using OpenFileDialog dialog = new()
            {
                Title = "Select supporting documentation",
                Multiselect = true,
                Filter =
                    "Documents|" +
                    "*.pdf;*.doc;*.docx;*.txt;*.png;*.jpg;*.jpeg|" +
                    "All files|*.*"
            };

            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;

            foreach (string filePath in dialog.FileNames)
            {
                if (selectedDocumentPaths.Contains(
                        filePath,
                        StringComparer.OrdinalIgnoreCase))
                {
                    continue;
                }

                selectedDocumentPaths.Add(filePath);
                documentsListBox.Items.Add(
                    Path.GetFileName(filePath));
            }
        }
    }
}
