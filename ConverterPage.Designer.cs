namespace CurrencyExchangeApp
{
    partial class ConverterPage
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
            this.lblFrom = new System.Windows.Forms.Label();
            this.cmbFrom = new System.Windows.Forms.ComboBox();
            this.lblAmount = new System.Windows.Forms.Label();
            this.txtAmount = new System.Windows.Forms.TextBox();
            this.btnSwap = new System.Windows.Forms.Button();
            this.lblTo = new System.Windows.Forms.Label();
            this.cmbTo = new System.Windows.Forms.ComboBox();
            this.lblResult = new System.Windows.Forms.Label();
            this.txtResult = new System.Windows.Forms.TextBox();
            this.btnConvert = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.lblRate = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblDate
            // 
            this.lblDate.Location = new System.Drawing.Point(30, 15);
            this.lblDate.Name = "lblDate";
            this.lblDate.AutoSize = true;
            this.lblDate.Text = "";
            // 
            // lblFrom
            // 
            this.lblFrom.Location = new System.Drawing.Point(30, 60);
            this.lblFrom.Name = "lblFrom";
            this.lblFrom.AutoSize = true;
            this.lblFrom.Text = "من عملة";
            // 
            // cmbFrom
            // 
            this.cmbFrom.Location = new System.Drawing.Point(220, 57);
            this.cmbFrom.Name = "cmbFrom";
            this.cmbFrom.Size = new System.Drawing.Size(200, 28);
            this.cmbFrom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFrom.SelectedIndexChanged += new System.EventHandler(this.Input_Changed);
            // 
            // lblAmount
            // 
            this.lblAmount.Location = new System.Drawing.Point(30, 105);
            this.lblAmount.Name = "lblAmount";
            this.lblAmount.AutoSize = true;
            this.lblAmount.Text = "المبلغ";
            // 
            // txtAmount
            // 
            this.txtAmount.Location = new System.Drawing.Point(220, 102);
            this.txtAmount.Name = "txtAmount";
            this.txtAmount.Size = new System.Drawing.Size(200, 27);
            this.txtAmount.Text = "100";
            this.txtAmount.TextChanged += new System.EventHandler(this.Input_Changed);
            // 
            // btnSwap
            // 
            this.btnSwap.Location = new System.Drawing.Point(220, 142);
            this.btnSwap.Name = "btnSwap";
            this.btnSwap.Size = new System.Drawing.Size(150, 36);
            this.btnSwap.Text = "تبديل العملات";
            this.btnSwap.UseVisualStyleBackColor = true;
            this.btnSwap.Click += new System.EventHandler(this.btnSwap_Click);
            // 
            // lblTo
            // 
            this.lblTo.Location = new System.Drawing.Point(30, 195);
            this.lblTo.Name = "lblTo";
            this.lblTo.AutoSize = true;
            this.lblTo.Text = "إلى عملة";
            // 
            // cmbTo
            // 
            this.cmbTo.Location = new System.Drawing.Point(220, 192);
            this.cmbTo.Name = "cmbTo";
            this.cmbTo.Size = new System.Drawing.Size(200, 28);
            this.cmbTo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTo.SelectedIndexChanged += new System.EventHandler(this.Input_Changed);
            // 
            // lblResult
            // 
            this.lblResult.Location = new System.Drawing.Point(30, 240);
            this.lblResult.Name = "lblResult";
            this.lblResult.AutoSize = true;
            this.lblResult.Text = "المبلغ بعد التحويل";
            // 
            // txtResult
            // 
            this.txtResult.Location = new System.Drawing.Point(220, 237);
            this.txtResult.Name = "txtResult";
            this.txtResult.Size = new System.Drawing.Size(200, 27);
            this.txtResult.ReadOnly = true;
            // 
            // btnConvert
            // 
            this.btnConvert.Location = new System.Drawing.Point(30, 285);
            this.btnConvert.Name = "btnConvert";
            this.btnConvert.Size = new System.Drawing.Size(150, 36);
            this.btnConvert.Text = "تحويل";
            this.btnConvert.UseVisualStyleBackColor = true;
            this.btnConvert.Click += new System.EventHandler(this.btnConvert_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(220, 285);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(150, 36);
            this.btnAdd.Text = "إضافة للمفضلة";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // lblRate
            // 
            this.lblRate.Location = new System.Drawing.Point(30, 340);
            this.lblRate.Name = "lblRate";
            this.lblRate.AutoSize = true;
            this.lblRate.Text = "";
            // 
            // ConverterPage
            // 
            this.ClientSize = new System.Drawing.Size(780, 500);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.lblFrom);
            this.Controls.Add(this.cmbFrom);
            this.Controls.Add(this.lblAmount);
            this.Controls.Add(this.txtAmount);
            this.Controls.Add(this.btnSwap);
            this.Controls.Add(this.lblTo);
            this.Controls.Add(this.cmbTo);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.txtResult);
            this.Controls.Add(this.btnConvert);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.lblRate);
            this.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.Name = "ConverterPage";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.Text = "Currency Exchange Application";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.ComboBox cmbFrom;
        private System.Windows.Forms.Label lblAmount;
        private System.Windows.Forms.TextBox txtAmount;
        private System.Windows.Forms.Button btnSwap;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.ComboBox cmbTo;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.TextBox txtResult;
        private System.Windows.Forms.Button btnConvert;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Label lblRate;
    }
}
