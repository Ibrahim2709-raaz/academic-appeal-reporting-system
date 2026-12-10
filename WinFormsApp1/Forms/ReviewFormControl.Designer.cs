namespace WinFormsApp1
{
    partial class ReviewFormControl
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            pageLayout = new TableLayoutPanel();
            headerLayout = new TableLayoutPanel();
            stepLabel = new Label();
            roleTitleLabel = new Label();
            guidanceLabel = new Label();
            contentLayout = new TableLayoutPanel();
            summaryPanel = new Panel();
            summaryLayout = new TableLayoutPanel();
            summaryHeadingLabel = new Label();
            studentNameLabel = new Label();
            studentNameTextBox = new TextBox();
            studentIdLabel = new Label();
            studentIdTextBox = new TextBox();
            courseLabel = new Label();
            courseTextBox = new TextBox();
            instructorLabel = new Label();
            instructorTextBox = new TextBox();
            deliveryLabel = new Label();
            deliveryTextBox = new TextBox();
            responsePanel = new Panel();
            responseLayout = new TableLayoutPanel();
            responseHeadingLabel = new Label();
            appealContextLabel = new Label();
            appealContextTextBox = new TextBox();
            responseLabel = new Label();
            responseTextBox = new TextBox();
            responseFooterLayout = new TableLayoutPanel();
            statusLayout = new TableLayoutPanel();
            statusLabel = new Label();
            statusComboBox = new ComboBox();
            documentsLayout = new TableLayoutPanel();
            documentsLabel = new Label();
            documentPickerLayout = new TableLayoutPanel();
            documentsListBox = new ListBox();
            addFileButton = new Button();
            actionsPanel = new FlowLayoutPanel();
            primaryButton = new Button();
            saveDraftButton = new Button();
            keywordSearchButton = new Button();
            pageLayout.SuspendLayout();
            headerLayout.SuspendLayout();
            contentLayout.SuspendLayout();
            summaryPanel.SuspendLayout();
            summaryLayout.SuspendLayout();
            responsePanel.SuspendLayout();
            responseLayout.SuspendLayout();
            responseFooterLayout.SuspendLayout();
            statusLayout.SuspendLayout();
            documentsLayout.SuspendLayout();
            documentPickerLayout.SuspendLayout();
            actionsPanel.SuspendLayout();
            SuspendLayout();
            // 
            // pageLayout
            // 
            pageLayout.ColumnCount = 1;
            pageLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            pageLayout.Controls.Add(headerLayout, 0, 0);
            pageLayout.Controls.Add(contentLayout, 0, 1);
            pageLayout.Controls.Add(actionsPanel, 0, 2);
            pageLayout.Dock = DockStyle.Fill;
            pageLayout.Location = new Point(0, 0);
            pageLayout.Name = "pageLayout";
            pageLayout.Padding = new Padding(24, 18, 24, 14);
            pageLayout.RowCount = 3;
            pageLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 96F));
            pageLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pageLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
            pageLayout.TabIndex = 0;
            // 
            // headerLayout
            // 
            headerLayout.ColumnCount = 1;
            headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            headerLayout.Controls.Add(stepLabel, 0, 0);
            headerLayout.Controls.Add(roleTitleLabel, 0, 1);
            headerLayout.Controls.Add(guidanceLabel, 0, 2);
            headerLayout.Dock = DockStyle.Fill;
            headerLayout.Margin = new Padding(0);
            headerLayout.Name = "headerLayout";
            headerLayout.RowCount = 3;
            headerLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            headerLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 43F));
            headerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            // 
            // header labels
            // 
            stepLabel.AutoSize = true;
            stepLabel.Dock = DockStyle.Fill;
            stepLabel.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            stepLabel.ForeColor = Color.FromArgb(37, 99, 235);
            stepLabel.Margin = new Padding(0);
            stepLabel.Name = "stepLabel";
            stepLabel.Text = "ACADEMIC APPEAL - STEP";
            roleTitleLabel.AutoSize = true;
            roleTitleLabel.Dock = DockStyle.Fill;
            roleTitleLabel.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold);
            roleTitleLabel.ForeColor = Color.FromArgb(28, 39, 58);
            roleTitleLabel.Margin = new Padding(0);
            roleTitleLabel.Name = "roleTitleLabel";
            roleTitleLabel.Text = "Appeal reviewer";
            roleTitleLabel.TextAlign = ContentAlignment.MiddleLeft;
            guidanceLabel.AutoSize = true;
            guidanceLabel.Dock = DockStyle.Fill;
            guidanceLabel.ForeColor = Color.FromArgb(90, 102, 120);
            guidanceLabel.Margin = new Padding(0);
            guidanceLabel.Name = "guidanceLabel";
            guidanceLabel.Text = "Review the appeal and record the outcome of your communication.";
            // 
            // contentLayout
            // 
            contentLayout.ColumnCount = 2;
            contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
            contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64F));
            contentLayout.Controls.Add(summaryPanel, 0, 0);
            contentLayout.Controls.Add(responsePanel, 1, 0);
            contentLayout.Dock = DockStyle.Fill;
            contentLayout.Margin = new Padding(0);
            contentLayout.Name = "contentLayout";
            contentLayout.RowCount = 1;
            contentLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            // 
            // summaryPanel
            // 
            summaryPanel.BackColor = Color.White;
            summaryPanel.BorderStyle = BorderStyle.FixedSingle;
            summaryPanel.Controls.Add(summaryLayout);
            summaryPanel.Dock = DockStyle.Fill;
            summaryPanel.Margin = new Padding(0, 0, 8, 8);
            summaryPanel.Name = "summaryPanel";
            summaryPanel.Padding = new Padding(18);
            // 
            // summaryLayout
            // 
            summaryLayout.ColumnCount = 2;
            summaryLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
            summaryLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
            summaryLayout.Controls.Add(summaryHeadingLabel, 0, 0);
            summaryLayout.Controls.Add(studentNameLabel, 0, 1);
            summaryLayout.Controls.Add(studentNameTextBox, 1, 1);
            summaryLayout.Controls.Add(studentIdLabel, 0, 2);
            summaryLayout.Controls.Add(studentIdTextBox, 1, 2);
            summaryLayout.Controls.Add(courseLabel, 0, 3);
            summaryLayout.Controls.Add(courseTextBox, 1, 3);
            summaryLayout.Controls.Add(instructorLabel, 0, 4);
            summaryLayout.Controls.Add(instructorTextBox, 1, 4);
            summaryLayout.Controls.Add(deliveryLabel, 0, 5);
            summaryLayout.Controls.Add(deliveryTextBox, 1, 5);
            summaryLayout.Dock = DockStyle.Fill;
            summaryLayout.Margin = new Padding(0);
            summaryLayout.Name = "summaryLayout";
            summaryLayout.RowCount = 7;
            summaryLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            summaryLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            summaryLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            summaryLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            summaryLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            summaryLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            summaryLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            summaryLayout.SetColumnSpan(summaryHeadingLabel, 2);
            summaryHeadingLabel.AutoSize = true;
            summaryHeadingLabel.Dock = DockStyle.Fill;
            summaryHeadingLabel.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            summaryHeadingLabel.ForeColor = Color.FromArgb(28, 39, 58);
            summaryHeadingLabel.Margin = new Padding(0);
            summaryHeadingLabel.Name = "summaryHeadingLabel";
            summaryHeadingLabel.Text = "Student and course";
            summaryHeadingLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // summary fields
            // 
            ConfigureSummaryLabel(studentNameLabel, "Student name");
            ConfigureSummaryLabel(studentIdLabel, "Student ID");
            ConfigureSummaryLabel(courseLabel, "Course");
            ConfigureSummaryLabel(instructorLabel, "Instructor / faculty member");
            ConfigureSummaryLabel(deliveryLabel, "Delivery");
            ConfigureReadOnlyTextBox(studentNameTextBox, "Submitted student name");
            ConfigureReadOnlyTextBox(studentIdTextBox, "Submitted student number");
            ConfigureReadOnlyTextBox(courseTextBox, "Course code and title");
            ConfigureReadOnlyTextBox(instructorTextBox, "Assigned reviewer");
            ConfigureReadOnlyTextBox(deliveryTextBox, "Campus or Open Learning");
            // 
            // responsePanel
            // 
            responsePanel.BackColor = Color.White;
            responsePanel.BorderStyle = BorderStyle.FixedSingle;
            responsePanel.Controls.Add(responseLayout);
            responsePanel.Dock = DockStyle.Fill;
            responsePanel.Margin = new Padding(8, 0, 0, 8);
            responsePanel.Name = "responsePanel";
            responsePanel.Padding = new Padding(18);
            // 
            // responseLayout
            // 
            responseLayout.ColumnCount = 1;
            responseLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            responseLayout.Controls.Add(responseHeadingLabel, 0, 0);
            responseLayout.Controls.Add(appealContextLabel, 0, 1);
            responseLayout.Controls.Add(appealContextTextBox, 0, 2);
            responseLayout.Controls.Add(responseLabel, 0, 3);
            responseLayout.Controls.Add(responseTextBox, 0, 4);
            responseLayout.Controls.Add(responseFooterLayout, 0, 5);
            responseLayout.Dock = DockStyle.Fill;
            responseLayout.Margin = new Padding(0);
            responseLayout.Name = "responseLayout";
            responseLayout.RowCount = 6;
            responseLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            responseLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            responseLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 76F));
            responseLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            responseLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            responseLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 94F));
            responseHeadingLabel.AutoSize = true;
            responseHeadingLabel.Dock = DockStyle.Fill;
            responseHeadingLabel.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            responseHeadingLabel.ForeColor = Color.FromArgb(28, 39, 58);
            responseHeadingLabel.Margin = new Padding(0);
            responseHeadingLabel.Name = "responseHeadingLabel";
            responseHeadingLabel.Text = "Reviewer response";
            responseHeadingLabel.TextAlign = ContentAlignment.MiddleLeft;
            appealContextLabel.AutoSize = true;
            appealContextLabel.Dock = DockStyle.Fill;
            appealContextLabel.ForeColor = Color.FromArgb(55, 65, 81);
            appealContextLabel.Margin = new Padding(0);
            appealContextLabel.Name = "appealContextLabel";
            appealContextLabel.Text = "Appeal summary and resolution requested";
            appealContextTextBox.BackColor = Color.FromArgb(249, 250, 251);
            appealContextTextBox.BorderStyle = BorderStyle.FixedSingle;
            appealContextTextBox.Dock = DockStyle.Fill;
            appealContextTextBox.Margin = new Padding(0, 0, 0, 6);
            appealContextTextBox.Multiline = true;
            appealContextTextBox.Name = "appealContextTextBox";
            appealContextTextBox.PlaceholderText = "The student's submitted appeal summary and requested resolution appear here.";
            appealContextTextBox.ReadOnly = true;
            responseLabel.AutoSize = true;
            responseLabel.Dock = DockStyle.Fill;
            responseLabel.ForeColor = Color.FromArgb(55, 65, 81);
            responseLabel.Margin = new Padding(0, 4, 0, 0);
            responseLabel.Name = "responseLabel";
            responseLabel.Text = "Response and outcome of communication";
            responseTextBox.BorderStyle = BorderStyle.FixedSingle;
            responseTextBox.Dock = DockStyle.Fill;
            responseTextBox.Margin = new Padding(0, 0, 0, 8);
            responseTextBox.Multiline = true;
            responseTextBox.Name = "responseTextBox";
            responseTextBox.PlaceholderText = "Describe your response, actions taken, and the outcome...";
            responseTextBox.ScrollBars = ScrollBars.Vertical;
            // 
            // response footer
            // 
            responseFooterLayout.ColumnCount = 2;
            responseFooterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
            responseFooterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
            responseFooterLayout.Controls.Add(statusLayout, 0, 0);
            responseFooterLayout.Controls.Add(documentsLayout, 1, 0);
            responseFooterLayout.Dock = DockStyle.Fill;
            responseFooterLayout.Margin = new Padding(0);
            responseFooterLayout.Name = "responseFooterLayout";
            responseFooterLayout.RowCount = 1;
            responseFooterLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            statusLayout.ColumnCount = 1;
            statusLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            statusLayout.Controls.Add(statusLabel, 0, 0);
            statusLayout.Controls.Add(statusComboBox, 0, 1);
            statusLayout.Dock = DockStyle.Fill;
            statusLayout.Margin = new Padding(0, 0, 10, 0);
            statusLayout.RowCount = 2;
            statusLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            statusLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            statusLabel.AutoSize = true;
            statusLabel.Dock = DockStyle.Fill;
            statusLabel.ForeColor = Color.FromArgb(55, 65, 81);
            statusLabel.Margin = new Padding(0);
            statusLabel.Text = "Review status";
            statusComboBox.Dock = DockStyle.Top;
            statusComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            statusComboBox.Items.AddRange(new object[] { "Select a status", "Resolved", "Unable to resolve", "More information required" });
            statusComboBox.Margin = new Padding(0);
            statusComboBox.SelectedIndex = 0;
            documentsLayout.ColumnCount = 1;
            documentsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            documentsLayout.Controls.Add(documentsLabel, 0, 0);
            documentsLayout.Controls.Add(documentPickerLayout, 0, 1);
            documentsLayout.Dock = DockStyle.Fill;
            documentsLayout.Margin = new Padding(10, 0, 0, 0);
            documentsLayout.RowCount = 2;
            documentsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            documentsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            documentsLabel.AutoSize = true;
            documentsLabel.Dock = DockStyle.Fill;
            documentsLabel.ForeColor = Color.FromArgb(55, 65, 81);
            documentsLabel.Margin = new Padding(0);
            documentsLabel.Text = "Supporting documentation (optional)";
            documentPickerLayout.ColumnCount = 2;
            documentPickerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            documentPickerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90F));
            documentPickerLayout.Controls.Add(documentsListBox, 0, 0);
            documentPickerLayout.Controls.Add(addFileButton, 1, 0);
            documentPickerLayout.Dock = DockStyle.Fill;
            documentPickerLayout.Margin = new Padding(0);
            documentPickerLayout.RowCount = 1;
            documentPickerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            documentsListBox.BorderStyle = BorderStyle.FixedSingle;
            documentsListBox.Dock = DockStyle.Fill;
            documentsListBox.IntegralHeight = false;
            documentsListBox.Margin = new Padding(0);
            addFileButton.BackColor = Color.FromArgb(229, 231, 235);
            addFileButton.Dock = DockStyle.Fill;
            addFileButton.FlatAppearance.BorderSize = 0;
            addFileButton.FlatStyle = FlatStyle.Flat;
            addFileButton.Margin = new Padding(8, 0, 0, 0);
            addFileButton.Text = "Add file";
            addFileButton.UseVisualStyleBackColor = false;
            addFileButton.Click += addFileButton_Click;
            // 
            // actionsPanel
            // 
            actionsPanel.Controls.Add(primaryButton);
            actionsPanel.Controls.Add(saveDraftButton);
            actionsPanel.Controls.Add(keywordSearchButton);
            actionsPanel.Dock = DockStyle.Fill;
            actionsPanel.FlowDirection = FlowDirection.RightToLeft;
            actionsPanel.Margin = new Padding(0);
            actionsPanel.Padding = new Padding(0, 8, 0, 0);
            primaryButton.BackColor = Color.FromArgb(37, 99, 235);
            primaryButton.Cursor = Cursors.Hand;
            primaryButton.FlatAppearance.BorderSize = 0;
            primaryButton.FlatStyle = FlatStyle.Flat;
            primaryButton.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            primaryButton.ForeColor = Color.White;
            primaryButton.Size = new Size(210, 42);
            primaryButton.Text = "Continue";
            primaryButton.UseVisualStyleBackColor = false;
            primaryButton.Click += primaryButton_Click;
            saveDraftButton.BackColor = Color.FromArgb(229, 231, 235);
            saveDraftButton.FlatAppearance.BorderSize = 0;
            saveDraftButton.FlatStyle = FlatStyle.Flat;
            saveDraftButton.ForeColor = Color.FromArgb(31, 41, 55);
            saveDraftButton.Margin = new Padding(3, 3, 12, 3);
            saveDraftButton.Size = new Size(120, 42);
            saveDraftButton.Text = "Save draft";
            saveDraftButton.UseVisualStyleBackColor = false;
            keywordSearchButton.BackColor = Color.FromArgb(229, 231, 235);
            keywordSearchButton.FlatAppearance.BorderSize = 0;
            keywordSearchButton.FlatStyle = FlatStyle.Flat;
            keywordSearchButton.ForeColor = Color.FromArgb(31, 41, 55);
            keywordSearchButton.Margin = new Padding(3, 3, 12, 3);
            keywordSearchButton.Size = new Size(190, 42);
            keywordSearchButton.Text = "Search previous cases";
            keywordSearchButton.UseVisualStyleBackColor = false;
            keywordSearchButton.Visible = false;
            keywordSearchButton.Click += keywordSearchButton_Click;
            // 
            // ReviewFormControl
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(245, 247, 250);
            Controls.Add(pageLayout);
            Font = new Font("Segoe UI", 10F);
            Name = "ReviewFormControl";
            Size = new Size(1180, 650);
            pageLayout.ResumeLayout(false);
            headerLayout.ResumeLayout(false);
            headerLayout.PerformLayout();
            contentLayout.ResumeLayout(false);
            summaryPanel.ResumeLayout(false);
            summaryLayout.ResumeLayout(false);
            summaryLayout.PerformLayout();
            responsePanel.ResumeLayout(false);
            responseLayout.ResumeLayout(false);
            responseLayout.PerformLayout();
            responseFooterLayout.ResumeLayout(false);
            statusLayout.ResumeLayout(false);
            statusLayout.PerformLayout();
            documentsLayout.ResumeLayout(false);
            documentsLayout.PerformLayout();
            documentPickerLayout.ResumeLayout(false);
            actionsPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        private static void ConfigureSummaryLabel(Label label, string text)
        {
            label.AutoSize = true;
            label.Dock = DockStyle.Fill;
            label.ForeColor = Color.FromArgb(55, 65, 81);
            label.Margin = new Padding(0, 0, 8, 0);
            label.Text = text;
            label.TextAlign = ContentAlignment.MiddleLeft;
        }

        private static void ConfigureReadOnlyTextBox(TextBox textBox, string placeholder)
        {
            textBox.BackColor = Color.FromArgb(249, 250, 251);
            textBox.BorderStyle = BorderStyle.FixedSingle;
            textBox.Dock = DockStyle.Fill;
            textBox.Margin = new Padding(0, 5, 0, 5);
            textBox.PlaceholderText = placeholder;
            textBox.ReadOnly = true;
        }

        #endregion

        private TableLayoutPanel pageLayout;
        private TableLayoutPanel headerLayout;
        private Label stepLabel;
        private Label roleTitleLabel;
        private Label guidanceLabel;
        private TableLayoutPanel contentLayout;
        private Panel summaryPanel;
        private TableLayoutPanel summaryLayout;
        private Label summaryHeadingLabel;
        private Label studentNameLabel;
        private TextBox studentNameTextBox;
        private Label studentIdLabel;
        private TextBox studentIdTextBox;
        private Label courseLabel;
        private TextBox courseTextBox;
        private Label instructorLabel;
        private TextBox instructorTextBox;
        private Label deliveryLabel;
        private TextBox deliveryTextBox;
        private Panel responsePanel;
        private TableLayoutPanel responseLayout;
        private Label responseHeadingLabel;
        private Label appealContextLabel;
        private TextBox appealContextTextBox;
        private Label responseLabel;
        private TextBox responseTextBox;
        private TableLayoutPanel responseFooterLayout;
        private TableLayoutPanel statusLayout;
        private Label statusLabel;
        private ComboBox statusComboBox;
        private TableLayoutPanel documentsLayout;
        private Label documentsLabel;
        private TableLayoutPanel documentPickerLayout;
        private ListBox documentsListBox;
        private Button addFileButton;
        private FlowLayoutPanel actionsPanel;
        private Button primaryButton;
        private Button saveDraftButton;
        private Button keywordSearchButton;
    }
}
