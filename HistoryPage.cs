using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace CurrencyExchangeApp
{
    public partial class HistoryPage : PageForm
    {
        private readonly IRateArchive archive;
        public override string Title { get { return "التحليل التاريخي مقابل الدولار"; } }

        public HistoryPage(IRateArchive archive)
        {
            InitializeComponent();
            this.archive = archive;
            if (archive.Latest != null) { dtpFrom.Value = archive.Days[0].Date; dtpTo.Value = archive.Latest.Date; }
            cmbCode.Items.AddRange(archive.Days.SelectMany(d => d.Rates.Keys).Distinct().Where(c => c != "USD").ToArray());
            if (cmbCode.Items.Count > 0) cmbCode.SelectedIndex = 0;
        }

        private void btnDraw_Click(object sender, EventArgs e)
        {
            chartRates.Series.Clear(); lblStats.Text = "";
            if (dtpFrom.Value.Date > dtpTo.Value.Date) { Msg("تاريخ البداية بعد تاريخ النهاية"); return; }
            var points = archive.Days
                .Where(d => d.Date >= dtpFrom.Value.Date && d.Date <= dtpTo.Value.Date && d.Rates.ContainsKey(cmbCode.Text))
                .ToList();
            if (points.Count == 0) { Msg("لا توجد بيانات في هذه الفترة"); return; }
            var line = new Series { ChartType = SeriesChartType.Line, BorderWidth = 2, MarkerStyle = MarkerStyle.Circle, MarkerSize = 8 };
            foreach (var p in points) line.Points.AddXY(p.Date.ToString("yyyy-MM-dd", En), (double)p.Rates[cmbCode.Text]);
            chartRates.Series.Add(line);
            var values = points.Select(p => p.Rates[cmbCode.Text]).ToList();
            lblStats.Text = string.Format(En, "عدد الأيام: {0} | أدنى: {1:0.0000} | أعلى: {2:0.0000} | المتوسط: {3:0.0000}",
                values.Count, values.Min(), values.Max(), values.Average());
        }
    }
}
