namespace CurrencyExchangeApp
{
    partial class HomePage
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblInfo = new System.Windows.Forms.Label();
            this.lblHint = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblInfo
            // 
            this.lblInfo.Location = new System.Drawing.Point(30, 20);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.AutoSize = true;
            this.lblInfo.Text = "إدارة أسعار الصرف وتحويل العملات وتحليلها تاريخياً.";
            // 
            // lblHint
            // 
            this.lblHint.Location = new System.Drawing.Point(30, 60);
            this.lblHint.Name = "lblHint";
            this.lblHint.AutoSize = true;
            this.lblHint.Text = "اختر من القائمة الجانبية.";
            // 
            // HomePage
            // 
            this.ClientSize = new System.Drawing.Size(780, 500);
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.lblHint);
            this.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.Name = "HomePage";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.Text = "Currency Exchange Application";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.Label lblHint;
    }
}
