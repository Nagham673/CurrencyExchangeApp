namespace CurrencyExchangeApp
{
    partial class FavoritesPage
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
            this.btnUse = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.dgvFav = new System.Windows.Forms.DataGridView();
            this.col1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFav)).BeginInit();
            this.SuspendLayout();
            // 
            // btnUse
            // 
            this.btnUse.Location = new System.Drawing.Point(20, 15);
            this.btnUse.Name = "btnUse";
            this.btnUse.Size = new System.Drawing.Size(150, 36);
            this.btnUse.Text = "استخدام الزوج";
            this.btnUse.UseVisualStyleBackColor = true;
            this.btnUse.Click += new System.EventHandler(this.btnUse_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(190, 15);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(150, 36);
            this.btnDelete.Text = "حذف المحدد";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // dgvFav
            // 
            this.dgvFav.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.col1, this.col2 });
            this.dgvFav.Location = new System.Drawing.Point(20, 70);
            this.dgvFav.Name = "dgvFav";
            this.dgvFav.Size = new System.Drawing.Size(740, 400);
            this.dgvFav.AllowUserToAddRows = false;
            this.dgvFav.AllowUserToDeleteRows = false;
            this.dgvFav.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvFav.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvFav.BackgroundColor = System.Drawing.Color.White;
            this.dgvFav.MinimumSize = new System.Drawing.Size(300, 150);
            this.dgvFav.MultiSelect = false;
            this.dgvFav.ReadOnly = true;
            this.dgvFav.RowHeadersVisible = false;
            this.dgvFav.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvFav.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvFav_CellDoubleClick);
            // 
            // col1
            // 
            this.col1.Name = "col1";
            this.col1.HeaderText = "من عملة";
            this.col1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // col2
            // 
            this.col2.Name = "col2";
            this.col2.HeaderText = "إلى عملة";
            this.col2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // FavoritesPage
            // 
            this.ClientSize = new System.Drawing.Size(780, 500);
            this.Controls.Add(this.btnUse);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.dgvFav);
            this.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.Name = "FavoritesPage";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.Text = "Currency Exchange Application";
            ((System.ComponentModel.ISupportInitialize)(this.dgvFav)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Button btnUse;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.DataGridView dgvFav;
        private System.Windows.Forms.DataGridViewTextBoxColumn col1;
        private System.Windows.Forms.DataGridViewTextBoxColumn col2;
    }
}
