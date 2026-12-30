namespace CurrencyExchangeApp
{
    partial class HistoryPage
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
            this.lblFrom = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.lblTo = new System.Windows.Forms.Label();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.lblCode = new System.Windows.Forms.Label();
            this.cmbCode = new System.Windows.Forms.ComboBox();
            this.btnDraw = new System.Windows.Forms.Button();
            this.chartRates = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.lblStats = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.chartRates)).BeginInit();
            this.SuspendLayout();
            // 
            // lblFrom
            // 
            this.lblFrom.Location = new System.Drawing.Point(20, 20);
            this.lblFrom.Name = "lblFrom";
            this.lblFrom.AutoSize = true;
            this.lblFrom.Text = "من تاريخ";
            // 
            // dtpFrom
            // 
            this.dtpFrom.Location = new System.Drawing.Point(110, 17);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new System.Drawing.Size(180, 27);
            this.dtpFrom.CustomFormat = "yyyy-MM-dd";
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFrom.RightToLeftLayout = true;
            // 
            // lblTo
            // 
            this.lblTo.Location = new System.Drawing.Point(20, 62);
            this.lblTo.Name = "lblTo";
            this.lblTo.AutoSize = true;
            this.lblTo.Text = "إلى تاريخ";
            // 
            // dtpTo
            // 
            this.dtpTo.Location = new System.Drawing.Point(110, 59);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new System.Drawing.Size(180, 27);
            this.dtpTo.CustomFormat = "yyyy-MM-dd";
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTo.RightToLeftLayout = true;
            // 
            // lblCode
            // 
            this.lblCode.Location = new System.Drawing.Point(320, 20);
            this.lblCode.Name = "lblCode";
            this.lblCode.AutoSize = true;
            this.lblCode.Text = "العملة";
            // 
            // cmbCode
            // 
            this.cmbCode.Location = new System.Drawing.Point(390, 17);
            this.cmbCode.Name = "cmbCode";
            this.cmbCode.Size = new System.Drawing.Size(200, 28);
            this.cmbCode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            // 
            // btnDraw
            // 
            this.btnDraw.Location = new System.Drawing.Point(390, 55);
            this.btnDraw.Name = "btnDraw";
            this.btnDraw.Size = new System.Drawing.Size(150, 36);
            this.btnDraw.Text = "عرض الرسم";
            this.btnDraw.UseVisualStyleBackColor = true;
            this.btnDraw.Click += new System.EventHandler(this.btnDraw_Click);
            // 
            // chartRates
            // 
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            chartArea1.Name = "ChartArea1";
            chartArea1.AxisX.Title = "التاريخ";
            chartArea1.AxisY.Title = "الوحدات لكل دولار";
            chartArea1.AxisY.IsStartedFromZero = false;
            chartArea1.AxisY.LabelStyle.Format = "0.0000";
            this.chartRates.ChartAreas.Add(chartArea1);
            this.chartRates.Location = new System.Drawing.Point(20, 110);
            this.chartRates.Name = "chartRates";
            this.chartRates.Size = new System.Drawing.Size(740, 340);
            this.chartRates.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.chartRates.MinimumSize = new System.Drawing.Size(300, 200);
            // 
            // lblStats
            // 
            this.lblStats.Location = new System.Drawing.Point(20, 460);
            this.lblStats.Name = "lblStats";
            this.lblStats.Size = new System.Drawing.Size(740, 30);
            this.lblStats.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            // 
            // HistoryPage
            // 
            this.ClientSize = new System.Drawing.Size(780, 500);
            this.Controls.Add(this.lblFrom);
            this.Controls.Add(this.dtpFrom);
            this.Controls.Add(this.lblTo);
            this.Controls.Add(this.dtpTo);
            this.Controls.Add(this.lblCode);
            this.Controls.Add(this.cmbCode);
            this.Controls.Add(this.btnDraw);
            this.Controls.Add(this.chartRates);
            this.Controls.Add(this.lblStats);
            this.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.Name = "HistoryPage";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.Text = "Currency Exchange Application";
            ((System.ComponentModel.ISupportInitialize)(this.chartRates)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.Label lblCode;
        private System.Windows.Forms.ComboBox cmbCode;
        private System.Windows.Forms.Button btnDraw;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartRates;
        private System.Windows.Forms.Label lblStats;
    }
}
