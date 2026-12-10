namespace WinFormsApp1
{
    partial class InstructorReviewForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && components != null) components.Dispose(); base.Dispose(disposing); }

        private void InitializeComponent()
        {
            reviewControl = new ReviewFormControl();
            SuspendLayout();
            // 
            // reviewControl
            // 
            reviewControl.ActionText = "Continue to Step 2";
            reviewControl.BackColor = Color.FromArgb(245, 247, 250);
            reviewControl.Dock = DockStyle.Fill;
            reviewControl.Font = new Font("Segoe UI", 10F);
            reviewControl.GuidanceText = "Review the student's appeal and record the outcome of your communication.";
            reviewControl.Location = new Point(0, 0);
            reviewControl.Margin = new Padding(6);
            reviewControl.Name = "reviewControl";
            reviewControl.ResponseTitle = "Instructor / faculty member response";
            reviewControl.RoleTitle = "Instructor or Open Learning Faculty Member";
            reviewControl.Size = new Size(1770, 975);
            reviewControl.StepText = "ACADEMIC APPEAL - STEP 1";
            reviewControl.TabIndex = 0;
            // 
            // InstructorReviewForm
            // 
            AutoScaleDimensions = new SizeF(144F, 144F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(1770, 975);
            Controls.Add(reviewControl);
            Margin = new Padding(4);
            MinimumSize = new Size(1489, 902);
            Name = "InstructorReviewForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Instructor or Open Learning Faculty Member";
            Load += InstructorReviewForm_Load;
            ResumeLayout(false);
        }

        private ReviewFormControl reviewControl;
    }
}
