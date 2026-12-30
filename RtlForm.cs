using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace CurrencyExchangeApp
{
    public class RtlForm : Form
    {
        protected static readonly CultureInfo En = CultureInfo.InvariantCulture;
        public RtlForm()
        {
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            Font = new Font("Segoe UI", 11);
            Text = "Currency Exchange Application";
        }
        // رسائل بتنسيق عربي من اليمين لليسار
        protected static void Msg(string text)
        {
            MessageBox.Show(text, "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information,
                MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);
        }
    }
}
