namespace WinFormsApp1
{
    partial class ChairReviewForm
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
            reviewControl.ActionText = "Continue to Step 3";
            reviewControl.BackColor = Color.FromArgb(245, 247, 250);
            reviewControl.Dock = DockStyle.Fill;
            reviewControl.Font = new Font("Segoe UI", 10F);
            reviewControl.GuidanceText = "Department Chair applies to campus courses; Associate Director of Program Delivery applies to Open Learning courses.";
            reviewControl.Location = new Point(0, 0);
            reviewControl.Margin = new Padding(6, 6, 6, 6);
            reviewControl.Name = "reviewControl";
            reviewControl.ResponseTitle = "Chair / Associate Director response";
            reviewControl.RoleTitle = "Department Chair or Associate Director";
            reviewControl.Size = new Size(1770, 975);
            reviewControl.StepText = "ACADEMIC APPEAL - STEP 2";
            reviewControl.TabIndex = 0;
            reviewControl.Load += reviewControl_Load;
            // 
            // ChairReviewForm
            // 
            AutoScaleDimensions = new SizeF(144F, 144F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(1770, 975);
            Controls.Add(reviewControl);
            Margin = new Padding(4, 4, 4, 4);
            MinimumSize = new Size(1489, 902);
            Name = "ChairReviewForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Department Chair or Associate Director";
            ResumeLayout(false);
        }

        private ReviewFormControl reviewControl;
    }
}
