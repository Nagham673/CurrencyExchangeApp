using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace CurrencyExchangeApp
{
    public partial class ConverterPage : PageForm
    {
        private readonly DailyRates day;
        private readonly List<Tuple<string, string>> favorites;
        public override string Title { get { return "تحويل العملات"; } }

        public ConverterPage(DailyRates day, List<Tuple<string, string>> favorites, Tuple<string, string> pair)
        {
            InitializeComponent();
            this.day = day;
            this.favorites = favorites;
            lblDate.Text = "أحدث تاريخ للأسعار: " + day.Date.ToString("yyyy-MM-dd", En);
            var codes = day.Rates.Keys.ToArray();
            cmbFrom.Items.AddRange(codes);
            cmbTo.Items.AddRange(codes);
            cmbFrom.SelectedItem = pair == null ? "USD" : pair.Item1;
            cmbTo.SelectedItem = pair == null ? "ILS" : pair.Item2;
        }

        private void DoConvert(bool showError)
        {
            txtResult.Clear(); lblRate.Text = "";
            if (cmbFrom.SelectedItem == null || cmbTo.SelectedItem == null) return;
            decimal rf = day.Rates[cmbFrom.Text], rt = day.Rates[cmbTo.Text], a;
            lblRate.Text = "1 " + cmbFrom.Text + " = " + Converter.Convert(1, rf, rt).ToString("0.000000", En) + " " + cmbTo.Text;
            try
            {
                if (!decimal.TryParse(txtAmount.Text.Trim(), NumberStyles.AllowDecimalPoint, En, out a) || a < 0)
                    throw new FormatException("أدخل مبلغاً رقمياً غير سالب");
                txtResult.Text = Converter.Convert(a, rf, rt).ToString("0.0000", En) + " " + cmbTo.Text;
            }
            catch (Exception ex) when (ex is FormatException || ex is OverflowException)
            {
                if (showError) Msg(ex.Message);
            }
        }

        private void Input_Changed(object sender, EventArgs e) { DoConvert(false); }
        private void btnConvert_Click(object sender, EventArgs e) { DoConvert(true); }

        private void btnSwap_Click(object sender, EventArgs e)
        {
            var x = cmbFrom.SelectedIndex;
            cmbFrom.SelectedIndex = cmbTo.SelectedIndex;
            cmbTo.SelectedIndex = x;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var p = Tuple.Create(cmbFrom.Text, cmbTo.Text);
            if (favorites.Contains(p)) Msg("الزوج موجود مسبقاً");
            else { favorites.Add(p); Msg("تمت الإضافة"); }
        }
    }
}
