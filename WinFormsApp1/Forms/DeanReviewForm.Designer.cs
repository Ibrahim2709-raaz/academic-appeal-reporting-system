namespace WinFormsApp1
{
    partial class DeanReviewForm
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
            reviewControl.ActionText = "Complete review";
            reviewControl.BackColor = Color.FromArgb(245, 247, 250);
            reviewControl.Dock = DockStyle.Fill;
            reviewControl.Font = new Font("Segoe UI", 10F);
            reviewControl.GuidanceText = "This role is normally the Dean or an Associate Dean of the faculty offering the course.";
            reviewControl.Location = new Point(0, 0);
            reviewControl.Margin = new Padding(6);
            reviewControl.Name = "reviewControl";
            reviewControl.ResponseTitle = "Dean / designate response";
            reviewControl.RoleTitle = "Dean or Designate";
            reviewControl.Size = new Size(1770, 975);
            reviewControl.StepText = "ACADEMIC APPEAL - STEP 3";
            reviewControl.TabIndex = 0;
            reviewControl.Load += reviewControl_Load;
            // 
            // DeanReviewForm
            // 
            AutoScaleDimensions = new SizeF(144F, 144F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(1770, 975);
            Controls.Add(reviewControl);
            Margin = new Padding(4);
            MinimumSize = new Size(1489, 902);
            Name = "DeanReviewForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Dean or Designate";
            Load += DeanReviewForm_Load_1;
            ResumeLayout(false);
        }

        private ReviewFormControl reviewControl;
    }
}
