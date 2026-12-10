#nullable enable

namespace WinFormsApp1;

partial class Form1
{
    private System.ComponentModel.IContainer? components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            components?.Dispose();

        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        mainLayout = new TableLayoutPanel();
        headerPanel = new Panel();
        fileLabel = new Label();
        statusLabel = new Label();
        subtitleLabel = new Label();
        titleLabel = new Label();
        detailsLayout = new TableLayoutPanel();
        personalGroup = new GroupBox();
        personalLayout = new TableLayoutPanel();
        fullNameLabel = new Label();
        studentIdLabel = new Label();
        txtFullName = new TextBox();
        txtStudentId = new TextBox();
        emailLabel = new Label();
        phoneLabel = new Label();
        txtEmail = new TextBox();
        txtPhone = new TextBox();
        courseGroup = new GroupBox();
        courseLayout = new TableLayoutPanel();
        courseCodeLabel = new Label();
        courseTitleLabel = new Label();
        txtCourseCode = new TextBox();
        txtCourseTitle = new TextBox();
        instructorLabel = new Label();
        termOptionRadio = new RadioButton();
        txtInstructor = new TextBox();
        termComboBox = new ComboBox();
        startDateOptionRadio = new RadioButton();
        startDatePicker = new DateTimePicker();
        summaryGroup = new GroupBox();
        txtAppealSummary = new TextBox();
        resolutionGroup = new GroupBox();
        txtResolution = new TextBox();
        actionPanel = new FlowLayoutPanel();
        btnSubmit = new Button();
        btnSave = new Button();
        btnOpen = new Button();
        btnNew = new Button();
        errorProvider = new ErrorProvider(components);
        mainLayout.SuspendLayout();
        headerPanel.SuspendLayout();
        detailsLayout.SuspendLayout();
        personalGroup.SuspendLayout();
        personalLayout.SuspendLayout();
        courseGroup.SuspendLayout();
        courseLayout.SuspendLayout();
        summaryGroup.SuspendLayout();
        resolutionGroup.SuspendLayout();
        actionPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
        SuspendLayout();
        // 
        // mainLayout
        // 
        mainLayout.ColumnCount = 1;
        mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        mainLayout.Controls.Add(headerPanel, 0, 0);
        mainLayout.Controls.Add(detailsLayout, 0, 1);
        mainLayout.Controls.Add(summaryGroup, 0, 2);
        mainLayout.Controls.Add(resolutionGroup, 0, 3);
        mainLayout.Controls.Add(actionPanel, 0, 4);
        mainLayout.Dock = DockStyle.Fill;
        mainLayout.Location = new Point(0, 0);
        mainLayout.Name = "mainLayout";
        mainLayout.Padding = new Padding(18, 14, 18, 14);
        mainLayout.RowCount = 5;
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 94F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 275F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F));
        mainLayout.Size = new Size(1120, 820);
        mainLayout.TabIndex = 0;
        // 
        // headerPanel
        // 
        headerPanel.Controls.Add(fileLabel);
        headerPanel.Controls.Add(statusLabel);
        headerPanel.Controls.Add(subtitleLabel);
        headerPanel.Controls.Add(titleLabel);
        headerPanel.Dock = DockStyle.Fill;
        headerPanel.Location = new Point(21, 17);
        headerPanel.Name = "headerPanel";
        headerPanel.Size = new Size(1078, 88);
        headerPanel.TabIndex = 0;
        // 
        // fileLabel
        // 
        fileLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        fileLabel.ForeColor = Color.FromArgb(100, 116, 139);
        fileLabel.Location = new Point(728, 50);
        fileLabel.Name = "fileLabel";
        fileLabel.Size = new Size(350, 25);
        fileLabel.TabIndex = 3;
        fileLabel.Text = "Not saved";
        fileLabel.TextAlign = ContentAlignment.MiddleRight;
        // 
        // statusLabel
        // 
        statusLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        statusLabel.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
        statusLabel.ForeColor = Color.FromArgb(37, 99, 235);
        statusLabel.Location = new Point(668, 16);
        statusLabel.Name = "statusLabel";
        statusLabel.Size = new Size(410, 28);
        statusLabel.TabIndex = 2;
        statusLabel.TextAlign = ContentAlignment.MiddleRight;
        // 
        // subtitleLabel
        // 
        subtitleLabel.AutoSize = true;
        subtitleLabel.ForeColor = Color.FromArgb(100, 116, 139);
        subtitleLabel.Location = new Point(3, 53);
        subtitleLabel.Name = "subtitleLabel";
        subtitleLabel.Size = new Size(452, 28);
        subtitleLabel.TabIndex = 1;
        subtitleLabel.Text = "Save a draft before submitting the student section.";
        // 
        // titleLabel
        // 
        titleLabel.AutoSize = true;
        titleLabel.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold);
        titleLabel.ForeColor = Color.FromArgb(30, 41, 59);
        titleLabel.Location = new Point(0, 0);
        titleLabel.Name = "titleLabel";
        titleLabel.Size = new Size(544, 60);
        titleLabel.TabIndex = 0;
        titleLabel.Text = "Student Academic Appeal";
        // 
        // detailsLayout
        // 
        detailsLayout.ColumnCount = 2;
        detailsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        detailsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        detailsLayout.Controls.Add(personalGroup, 0, 0);
        detailsLayout.Controls.Add(courseGroup, 1, 0);
        detailsLayout.Dock = DockStyle.Fill;
        detailsLayout.Location = new Point(18, 108);
        detailsLayout.Margin = new Padding(0);
        detailsLayout.Name = "detailsLayout";
        detailsLayout.RowCount = 1;
        detailsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        detailsLayout.Size = new Size(1084, 275);
        detailsLayout.TabIndex = 1;
        // 
        // personalGroup
        // 
        personalGroup.Controls.Add(personalLayout);
        personalGroup.Dock = DockStyle.Fill;
        personalGroup.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
        personalGroup.Location = new Point(0, 0);
        personalGroup.Margin = new Padding(0, 0, 8, 8);
        personalGroup.Name = "personalGroup";
        personalGroup.Padding = new Padding(14, 10, 14, 14);
        personalGroup.Size = new Size(534, 267);
        personalGroup.TabIndex = 0;
        personalGroup.TabStop = false;
        personalGroup.Text = "Student information";
        // 
        // personalLayout
        // 
        personalLayout.ColumnCount = 2;
        personalLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        personalLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        personalLayout.Controls.Add(fullNameLabel, 0, 0);
        personalLayout.Controls.Add(studentIdLabel, 1, 0);
        personalLayout.Controls.Add(txtFullName, 0, 1);
        personalLayout.Controls.Add(txtStudentId, 1, 1);
        personalLayout.Controls.Add(emailLabel, 0, 2);
        personalLayout.Controls.Add(phoneLabel, 1, 2);
        personalLayout.Controls.Add(txtEmail, 0, 3);
        personalLayout.Controls.Add(txtPhone, 1, 3);
        personalLayout.Dock = DockStyle.Fill;
        personalLayout.Font = new Font("Segoe UI", 10F);
        personalLayout.Location = new Point(14, 38);
        personalLayout.Name = "personalLayout";
        personalLayout.RowCount = 5;
        personalLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
        personalLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
        personalLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
        personalLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
        personalLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        personalLayout.Size = new Size(506, 215);
        personalLayout.TabIndex = 0;
        // 
        // fullNameLabel
        // 
        fullNameLabel.AutoSize = true;
        fullNameLabel.Dock = DockStyle.Fill;
        fullNameLabel.ForeColor = Color.FromArgb(71, 85, 105);
        fullNameLabel.Location = new Point(0, 0);
        fullNameLabel.Margin = new Padding(0, 0, 8, 0);
        fullNameLabel.Name = "fullNameLabel";
        fullNameLabel.Size = new Size(245, 28);
        fullNameLabel.TabIndex = 0;
        fullNameLabel.Text = "Full name";
        fullNameLabel.TextAlign = ContentAlignment.BottomLeft;
        // 
        // studentIdLabel
        // 
        studentIdLabel.AutoSize = true;
        studentIdLabel.Dock = DockStyle.Fill;
        studentIdLabel.ForeColor = Color.FromArgb(71, 85, 105);
        studentIdLabel.Location = new Point(261, 0);
        studentIdLabel.Margin = new Padding(8, 0, 0, 0);
        studentIdLabel.Name = "studentIdLabel";
        studentIdLabel.Size = new Size(245, 28);
        studentIdLabel.TabIndex = 1;
        studentIdLabel.Text = "Student ID";
        studentIdLabel.TextAlign = ContentAlignment.BottomLeft;
        // 
        // txtFullName
        // 
        txtFullName.BorderStyle = BorderStyle.FixedSingle;
        txtFullName.Dock = DockStyle.Fill;
        txtFullName.Location = new Point(0, 28);
        txtFullName.Margin = new Padding(0, 0, 8, 8);
        txtFullName.Name = "txtFullName";
        txtFullName.PlaceholderText = "Enter full name";
        txtFullName.Size = new Size(245, 34);
        txtFullName.TabIndex = 2;
        // 
        // txtStudentId
        // 
        txtStudentId.BorderStyle = BorderStyle.FixedSingle;
        txtStudentId.Dock = DockStyle.Fill;
        txtStudentId.Location = new Point(261, 28);
        txtStudentId.Margin = new Padding(8, 0, 0, 8);
        txtStudentId.Name = "txtStudentId";
        txtStudentId.PlaceholderText = "Student number";
        txtStudentId.Size = new Size(245, 34);
        txtStudentId.TabIndex = 3;
        // 
        // emailLabel
        // 
        emailLabel.AutoSize = true;
        emailLabel.Dock = DockStyle.Fill;
        emailLabel.ForeColor = Color.FromArgb(71, 85, 105);
        emailLabel.Location = new Point(0, 77);
        emailLabel.Margin = new Padding(0, 4, 8, 0);
        emailLabel.Name = "emailLabel";
        emailLabel.Size = new Size(245, 28);
        emailLabel.TabIndex = 4;
        emailLabel.Text = "Email address";
        emailLabel.TextAlign = ContentAlignment.BottomLeft;
        // 
        // phoneLabel
        // 
        phoneLabel.AutoSize = true;
        phoneLabel.Dock = DockStyle.Fill;
        phoneLabel.ForeColor = Color.FromArgb(71, 85, 105);
        phoneLabel.Location = new Point(261, 77);
        phoneLabel.Margin = new Padding(8, 4, 0, 0);
        phoneLabel.Name = "phoneLabel";
        phoneLabel.Size = new Size(245, 28);
        phoneLabel.TabIndex = 5;
        phoneLabel.Text = "Phone number (optional)";
        phoneLabel.TextAlign = ContentAlignment.BottomLeft;
        // 
        // txtEmail
        // 
        txtEmail.BorderStyle = BorderStyle.FixedSingle;
        txtEmail.Dock = DockStyle.Fill;
        txtEmail.Location = new Point(0, 105);
        txtEmail.Margin = new Padding(0, 0, 8, 8);
        txtEmail.Name = "txtEmail";
        txtEmail.PlaceholderText = "student@email.com";
        txtEmail.Size = new Size(245, 34);
        txtEmail.TabIndex = 6;
        // 
        // txtPhone
        // 
        txtPhone.BorderStyle = BorderStyle.FixedSingle;
        txtPhone.Dock = DockStyle.Fill;
        txtPhone.Location = new Point(261, 105);
        txtPhone.Margin = new Padding(8, 0, 0, 8);
        txtPhone.Name = "txtPhone";
        txtPhone.PlaceholderText = "(250) 555-0123";
        txtPhone.Size = new Size(245, 34);
        txtPhone.TabIndex = 7;
        // 
        // courseGroup
        // 
        courseGroup.Controls.Add(courseLayout);
        courseGroup.Dock = DockStyle.Fill;
        courseGroup.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
        courseGroup.Location = new Point(550, 0);
        courseGroup.Margin = new Padding(8, 0, 0, 8);
        courseGroup.Name = "courseGroup";
        courseGroup.Padding = new Padding(14, 10, 14, 14);
        courseGroup.Size = new Size(534, 267);
        courseGroup.TabIndex = 1;
        courseGroup.TabStop = false;
        courseGroup.Text = "Course information";
        // 
        // courseLayout
        // 
        courseLayout.ColumnCount = 2;
        courseLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        courseLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        courseLayout.Controls.Add(courseCodeLabel, 0, 0);
        courseLayout.Controls.Add(courseTitleLabel, 1, 0);
        courseLayout.Controls.Add(txtCourseCode, 0, 1);
        courseLayout.Controls.Add(txtCourseTitle, 1, 1);
        courseLayout.Controls.Add(instructorLabel, 0, 2);
        courseLayout.Controls.Add(termOptionRadio, 1, 2);
        courseLayout.Controls.Add(txtInstructor, 0, 3);
        courseLayout.Controls.Add(termComboBox, 1, 3);
        courseLayout.Controls.Add(startDateOptionRadio, 0, 4);
        courseLayout.Controls.Add(startDatePicker, 1, 4);
        courseLayout.Dock = DockStyle.Fill;
        courseLayout.Font = new Font("Segoe UI", 10F);
        courseLayout.Location = new Point(14, 38);
        courseLayout.Name = "courseLayout";
        courseLayout.RowCount = 5;
        courseLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
        courseLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
        courseLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
        courseLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
        courseLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
        courseLayout.Size = new Size(506, 215);
        courseLayout.TabIndex = 0;
        // 
        // courseCodeLabel
        // 
        courseCodeLabel.AutoSize = true;
        courseCodeLabel.Dock = DockStyle.Fill;
        courseCodeLabel.ForeColor = Color.FromArgb(71, 85, 105);
        courseCodeLabel.Location = new Point(0, 0);
        courseCodeLabel.Margin = new Padding(0, 0, 8, 0);
        courseCodeLabel.Name = "courseCodeLabel";
        courseCodeLabel.Size = new Size(245, 28);
        courseCodeLabel.TabIndex = 0;
        courseCodeLabel.Text = "Course code";
        courseCodeLabel.TextAlign = ContentAlignment.BottomLeft;
        // 
        // courseTitleLabel
        // 
        courseTitleLabel.AutoSize = true;
        courseTitleLabel.Dock = DockStyle.Fill;
        courseTitleLabel.ForeColor = Color.FromArgb(71, 85, 105);
        courseTitleLabel.Location = new Point(261, 0);
        courseTitleLabel.Margin = new Padding(8, 0, 0, 0);
        courseTitleLabel.Name = "courseTitleLabel";
        courseTitleLabel.Size = new Size(245, 28);
        courseTitleLabel.TabIndex = 1;
        courseTitleLabel.Text = "Course title";
        courseTitleLabel.TextAlign = ContentAlignment.BottomLeft;
        // 
        // txtCourseCode
        // 
        txtCourseCode.BorderStyle = BorderStyle.FixedSingle;
        txtCourseCode.Dock = DockStyle.Fill;
        txtCourseCode.Location = new Point(0, 28);
        txtCourseCode.Margin = new Padding(0, 0, 8, 8);
        txtCourseCode.Name = "txtCourseCode";
        txtCourseCode.PlaceholderText = "e.g. COMP 1230";
        txtCourseCode.Size = new Size(245, 34);
        txtCourseCode.TabIndex = 2;
        // 
        // txtCourseTitle
        // 
        txtCourseTitle.BorderStyle = BorderStyle.FixedSingle;
        txtCourseTitle.Dock = DockStyle.Fill;
        txtCourseTitle.Location = new Point(261, 28);
        txtCourseTitle.Margin = new Padding(8, 0, 0, 8);
        txtCourseTitle.Name = "txtCourseTitle";
        txtCourseTitle.PlaceholderText = "Enter course title";
        txtCourseTitle.Size = new Size(245, 34);
        txtCourseTitle.TabIndex = 3;
        // 
        // instructorLabel
        // 
        instructorLabel.AutoSize = true;
        instructorLabel.Dock = DockStyle.Fill;
        instructorLabel.ForeColor = Color.FromArgb(71, 85, 105);
        instructorLabel.Location = new Point(0, 77);
        instructorLabel.Margin = new Padding(0, 4, 8, 0);
        instructorLabel.Name = "instructorLabel";
        instructorLabel.Size = new Size(245, 28);
        instructorLabel.TabIndex = 4;
        instructorLabel.Text = "Instructor / faculty member";
        instructorLabel.TextAlign = ContentAlignment.BottomLeft;
        // 
        // termOptionRadio
        // 
        termOptionRadio.AutoSize = true;
        termOptionRadio.Checked = true;
        termOptionRadio.Dock = DockStyle.Fill;
        termOptionRadio.Location = new Point(261, 76);
        termOptionRadio.Margin = new Padding(8, 3, 0, 0);
        termOptionRadio.Name = "termOptionRadio";
        termOptionRadio.Size = new Size(245, 29);
        termOptionRadio.TabIndex = 7;
        termOptionRadio.TabStop = true;
        termOptionRadio.Text = "Academic term";
        termOptionRadio.CheckedChanged += termOptionRadio_CheckedChanged;
        // 
        // txtInstructor
        // 
        txtInstructor.BorderStyle = BorderStyle.FixedSingle;
        txtInstructor.Dock = DockStyle.Fill;
        txtInstructor.Location = new Point(0, 105);
        txtInstructor.Margin = new Padding(0, 0, 8, 8);
        txtInstructor.Name = "txtInstructor";
        txtInstructor.PlaceholderText = "Instructor name";
        txtInstructor.Size = new Size(245, 34);
        txtInstructor.TabIndex = 8;
        // 
        // termComboBox
        // 
        termComboBox.Dock = DockStyle.Fill;
        termComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        termComboBox.Items.AddRange(new object[] { "Winter", "Summer", "Fall" });
        termComboBox.Location = new Point(261, 105);
        termComboBox.Margin = new Padding(8, 0, 0, 8);
        termComboBox.Name = "termComboBox";
        termComboBox.Size = new Size(245, 36);
        termComboBox.TabIndex = 8;
        // 
        // startDateOptionRadio
        // 
        startDateOptionRadio.AutoSize = true;
        startDateOptionRadio.Dock = DockStyle.Fill;
        startDateOptionRadio.Location = new Point(0, 153);
        startDateOptionRadio.Margin = new Padding(0, 3, 8, 0);
        startDateOptionRadio.Name = "startDateOptionRadio";
        startDateOptionRadio.Size = new Size(245, 62);
        startDateOptionRadio.TabIndex = 9;
        startDateOptionRadio.Text = "Open Learning start date";
        startDateOptionRadio.CheckedChanged += startDateOptionRadio_CheckedChanged;
        // 
        // startDatePicker
        // 
        startDatePicker.Dock = DockStyle.Fill;
        startDatePicker.Enabled = false;
        startDatePicker.Format = DateTimePickerFormat.Short;
        startDatePicker.Location = new Point(261, 153);
        startDatePicker.Margin = new Padding(8, 3, 0, 8);
        startDatePicker.Name = "startDatePicker";
        startDatePicker.Size = new Size(245, 34);
        startDatePicker.TabIndex = 10;
        // 
        // summaryGroup
        // 
        summaryGroup.Controls.Add(txtAppealSummary);
        summaryGroup.Dock = DockStyle.Fill;
        summaryGroup.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
        summaryGroup.Location = new Point(21, 386);
        summaryGroup.Name = "summaryGroup";
        summaryGroup.Padding = new Padding(14, 10, 14, 14);
        summaryGroup.Size = new Size(1078, 174);
        summaryGroup.TabIndex = 2;
        summaryGroup.TabStop = false;
        summaryGroup.Text = "Summary of appeal";
        // 
        // txtAppealSummary
        // 
        txtAppealSummary.AcceptsReturn = true;
        txtAppealSummary.BorderStyle = BorderStyle.FixedSingle;
        txtAppealSummary.Dock = DockStyle.Fill;
        txtAppealSummary.Font = new Font("Segoe UI", 10F);
        txtAppealSummary.Location = new Point(14, 38);
        txtAppealSummary.Multiline = true;
        txtAppealSummary.Name = "txtAppealSummary";
        txtAppealSummary.PlaceholderText = "Briefly describe the issue being appealed...";
        txtAppealSummary.ScrollBars = ScrollBars.Vertical;
        txtAppealSummary.Size = new Size(1050, 122);
        txtAppealSummary.TabIndex = 11;
        // 
        // resolutionGroup
        // 
        resolutionGroup.Controls.Add(txtResolution);
        resolutionGroup.Dock = DockStyle.Fill;
        resolutionGroup.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
        resolutionGroup.Location = new Point(21, 566);
        resolutionGroup.Name = "resolutionGroup";
        resolutionGroup.Padding = new Padding(14, 10, 14, 14);
        resolutionGroup.Size = new Size(1078, 174);
        resolutionGroup.TabIndex = 3;
        resolutionGroup.TabStop = false;
        resolutionGroup.Text = "Resolution being sought";
        // 
        // txtResolution
        // 
        txtResolution.AcceptsReturn = true;
        txtResolution.BorderStyle = BorderStyle.FixedSingle;
        txtResolution.Dock = DockStyle.Fill;
        txtResolution.Font = new Font("Segoe UI", 10F);
        txtResolution.Location = new Point(14, 38);
        txtResolution.Multiline = true;
        txtResolution.Name = "txtResolution";
        txtResolution.PlaceholderText = "Describe the outcome you are requesting...";
        txtResolution.ScrollBars = ScrollBars.Vertical;
        txtResolution.Size = new Size(1050, 122);
        txtResolution.TabIndex = 12;
        // 
        // actionPanel
        // 
        actionPanel.Controls.Add(btnSubmit);
        actionPanel.Controls.Add(btnSave);
        actionPanel.Controls.Add(btnOpen);
        actionPanel.Controls.Add(btnNew);
        actionPanel.Dock = DockStyle.Fill;
        actionPanel.FlowDirection = FlowDirection.RightToLeft;
        actionPanel.Location = new Point(18, 743);
        actionPanel.Margin = new Padding(0);
        actionPanel.Name = "actionPanel";
        actionPanel.Padding = new Padding(0, 10, 0, 0);
        actionPanel.Size = new Size(1084, 63);
        actionPanel.TabIndex = 4;
        // 
        // btnSubmit
        // 
        btnSubmit.BackColor = Color.FromArgb(37, 99, 235);
        btnSubmit.Cursor = Cursors.Hand;
        btnSubmit.FlatStyle = FlatStyle.Flat;
        btnSubmit.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
        btnSubmit.ForeColor = Color.White;
        btnSubmit.Location = new Point(939, 10);
        btnSubmit.Margin = new Padding(8, 0, 0, 0);
        btnSubmit.Name = "btnSubmit";
        btnSubmit.Size = new Size(145, 40);
        btnSubmit.TabIndex = 0;
        btnSubmit.Text = "Submit appeal";
        btnSubmit.UseVisualStyleBackColor = false;
        btnSubmit.Click += btnSubmit_Click;
        // 
        // btnSave
        // 
        btnSave.BackColor = Color.FromArgb(15, 118, 110);
        btnSave.Cursor = Cursors.Hand;
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
        btnSave.ForeColor = Color.White;
        btnSave.Location = new Point(786, 10);
        btnSave.Margin = new Padding(8, 0, 0, 0);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(145, 40);
        btnSave.TabIndex = 1;
        btnSave.Text = "Save draft";
        btnSave.UseVisualStyleBackColor = false;
        btnSave.Click += btnSave_Click;
        // 
        // btnOpen
        // 
        btnOpen.BackColor = Color.White;
        btnOpen.Cursor = Cursors.Hand;
        btnOpen.FlatStyle = FlatStyle.Flat;
        btnOpen.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
        btnOpen.ForeColor = Color.FromArgb(30, 41, 59);
        btnOpen.Location = new Point(633, 10);
        btnOpen.Margin = new Padding(8, 0, 0, 0);
        btnOpen.Name = "btnOpen";
        btnOpen.Size = new Size(145, 40);
        btnOpen.TabIndex = 2;
        btnOpen.Text = "Open appeal";
        btnOpen.UseVisualStyleBackColor = false;
        btnOpen.Click += btnOpen_Click;
        // 
        // btnNew
        // 
        btnNew.BackColor = Color.White;
        btnNew.Cursor = Cursors.Hand;
        btnNew.FlatStyle = FlatStyle.Flat;
        btnNew.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
        btnNew.ForeColor = Color.FromArgb(30, 41, 59);
        btnNew.Location = new Point(480, 10);
        btnNew.Margin = new Padding(8, 0, 0, 0);
        btnNew.Name = "btnNew";
        btnNew.Size = new Size(145, 40);
        btnNew.TabIndex = 3;
        btnNew.Text = "New appeal";
        btnNew.UseVisualStyleBackColor = false;
        btnNew.Click += btnNew_Click;
        // 
        // errorProvider
        // 
        errorProvider.ContainerControl = this;
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(144F, 144F);
        AutoScaleMode = AutoScaleMode.Dpi;
        AutoScroll = true;
        BackColor = Color.FromArgb(248, 250, 252);
        ClientSize = new Size(1120, 820);
        Controls.Add(mainLayout);
        Font = new Font("Segoe UI", 10F);
        MinimumSize = new Size(960, 760);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Academic Appeal System - Student";
        Load += Form1_Load;
        mainLayout.ResumeLayout(false);
        headerPanel.ResumeLayout(false);
        headerPanel.PerformLayout();
        detailsLayout.ResumeLayout(false);
        personalGroup.ResumeLayout(false);
        personalLayout.ResumeLayout(false);
        personalLayout.PerformLayout();
        courseGroup.ResumeLayout(false);
        courseLayout.ResumeLayout(false);
        courseLayout.PerformLayout();
        summaryGroup.ResumeLayout(false);
        summaryGroup.PerformLayout();
        resolutionGroup.ResumeLayout(false);
        resolutionGroup.PerformLayout();
        actionPanel.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private TableLayoutPanel mainLayout = null!;
    private Panel headerPanel = null!;
    private Label titleLabel = null!;
    private Label subtitleLabel = null!;
    private Label statusLabel = null!;
    private Label fileLabel = null!;
    private TableLayoutPanel detailsLayout = null!;
    private GroupBox personalGroup = null!;
    private TableLayoutPanel personalLayout = null!;
    private Label fullNameLabel = null!;
    private TextBox txtFullName = null!;
    private Label studentIdLabel = null!;
    private TextBox txtStudentId = null!;
    private Label emailLabel = null!;
    private TextBox txtEmail = null!;
    private Label phoneLabel = null!;
    private TextBox txtPhone = null!;
    private GroupBox courseGroup = null!;
    private TableLayoutPanel courseLayout = null!;
    private Label courseCodeLabel = null!;
    private TextBox txtCourseCode = null!;
    private Label courseTitleLabel = null!;
    private TextBox txtCourseTitle = null!;
    private Label instructorLabel = null!;
    private TextBox txtInstructor = null!;
    private RadioButton termOptionRadio = null!;
    private ComboBox termComboBox = null!;
    private RadioButton startDateOptionRadio = null!;
    private DateTimePicker startDatePicker = null!;
    private GroupBox summaryGroup = null!;
    private TextBox txtAppealSummary = null!;
    private GroupBox resolutionGroup = null!;
    private TextBox txtResolution = null!;
    private FlowLayoutPanel actionPanel = null!;
    private Button btnNew = null!;
    private Button btnOpen = null!;
    private Button btnSave = null!;
    private Button btnSubmit = null!;
    private ErrorProvider errorProvider = null!;
}
