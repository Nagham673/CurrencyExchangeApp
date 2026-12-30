namespace CurrencyExchangeApp
{
    partial class RatesPage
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
            this.lblDate = new System.Windows.Forms.Label();
            this.cmbDates = new System.Windows.Forms.ComboBox();
            this.btnImport = new System.Windows.Forms.Button();
            this.lblInfo = new System.Windows.Forms.Label();
            this.dgvRates = new System.Windows.Forms.DataGridView();
            this.col1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRates)).BeginInit();
            this.SuspendLayout();
            // 
            // lblDate
            // 
            this.lblDate.Location = new System.Drawing.Point(20, 20);
            this.lblDate.Name = "lblDate";
            this.lblDate.AutoSize = true;
            this.lblDate.Text = "التاريخ";
            // 
            // cmbDates
            // 
            this.cmbDates.Location = new System.Drawing.Point(90, 16);
            this.cmbDates.Name = "cmbDates";
            this.cmbDates.Size = new System.Drawing.Size(200, 28);
            this.cmbDates.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDates.SelectedIndexChanged += new System.EventHandler(this.cmbDates_SelectedIndexChanged);
            // 
            // btnImport
            // 
            this.btnImport.Location = new System.Drawing.Point(320, 12);
            this.btnImport.Name = "btnImport";
            this.btnImport.Size = new System.Drawing.Size(150, 36);
            this.btnImport.Text = "استيراد JSON";
            this.btnImport.UseVisualStyleBackColor = true;
            this.btnImport.Click += new System.EventHandler(this.btnImport_Click);
            // 
            // lblInfo
            // 
            this.lblInfo.Location = new System.Drawing.Point(20, 65);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.AutoSize = true;
            this.lblInfo.Text = "";
            // 
            // dgvRates
            // 
            this.dgvRates.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.col1, this.col2, this.col3 });
            this.dgvRates.Location = new System.Drawing.Point(20, 100);
            this.dgvRates.Name = "dgvRates";
            this.dgvRates.Size = new System.Drawing.Size(740, 380);
            this.dgvRates.AllowUserToAddRows = false;
            this.dgvRates.AllowUserToDeleteRows = false;
            this.dgvRates.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvRates.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRates.BackgroundColor = System.Drawing.Color.White;
            this.dgvRates.MinimumSize = new System.Drawing.Size(300, 150);
            this.dgvRates.MultiSelect = false;
            this.dgvRates.ReadOnly = true;
            this.dgvRates.RowHeadersVisible = false;
            this.dgvRates.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            // 
            // col1
            // 
            this.col1.Name = "col1";
            this.col1.HeaderText = "الرمز";
            this.col1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // col2
            // 
            this.col2.Name = "col2";
            this.col2.HeaderText = "العملة";
            this.col2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // col3
            // 
            this.col3.Name = "col3";
            this.col3.HeaderText = "لكل دولار";
            this.col3.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // RatesPage
            // 
            this.ClientSize = new System.Drawing.Size(780, 500);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.cmbDates);
            this.Controls.Add(this.btnImport);
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.dgvRates);
            this.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.Name = "RatesPage";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.Text = "Currency Exchange Application";
            ((System.ComponentModel.ISupportInitialize)(this.dgvRates)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.ComboBox cmbDates;
        private System.Windows.Forms.Button btnImport;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.DataGridView dgvRates;
        private System.Windows.Forms.DataGridViewTextBoxColumn col1;
        private System.Windows.Forms.DataGridViewTextBoxColumn col2;
        private System.Windows.Forms.DataGridViewTextBoxColumn col3;
    }
}
