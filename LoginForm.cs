using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace CurrencyExchangeApp
{
    public partial class LoginForm : RtlForm
    {
        public LoginForm() { InitializeComponent(); }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (txtUser.Text == "Admin" && txtPass.Text == "123") DialogResult = DialogResult.OK;
            else { Msg("اسم المستخدم أو كلمة المرور غير صحيحة"); txtPass.Clear(); txtPass.Focus(); }
        }
    }
}
