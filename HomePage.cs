using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace CurrencyExchangeApp
{
    public partial class HomePage : PageForm
    {
        public override string Title { get { return "مرحباً بك في نظام صرف العملات"; } }
        public HomePage() { InitializeComponent(); }
    }
}
