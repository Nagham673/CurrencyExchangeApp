using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace CurrencyExchangeApp
{
    public partial class RatesPage : PageForm
    {
        private static readonly Dictionary<string, string> Names = new Dictionary<string, string>
        {
            {"USD","دولار أمريكي"},{"ILS","شيكل"},{"JOD","دينار أردني"},{"EGP","جنيه مصري"},{"SAR","ريال سعودي"},
            {"AED","درهم إماراتي"},{"KWD","دينار كويتي"},{"QAR","ريال قطري"},{"BHD","دينار بحريني"},{"OMR","ريال عماني"},{"TRY","ليرة تركية"}
        };
        private readonly IRateArchive archive;
        public override string Title { get { return "أسعار العملات اليومية"; } }

        public RatesPage(IRateArchive archive)
        {
            InitializeComponent();
            this.archive = archive;
            FillDates();
        }

        private void FillDates()
        {
            cmbDates.Items.Clear();
            foreach (var d in archive.Days) cmbDates.Items.Add(d.Date.ToString("yyyy-MM-dd", En));
            if (cmbDates.Items.Count > 0) cmbDates.SelectedIndex = cmbDates.Items.Count - 1;
            else lblInfo.Text = "لا توجد أسعار، استورد ملف JSON";
        }

        private void cmbDates_SelectedIndexChanged(object sender, EventArgs e)
        {
            var day = archive.Days[cmbDates.SelectedIndex];
            dgvRates.Rows.Clear();
            foreach (var r in day.Rates)
                dgvRates.Rows.Add(r.Key, Names.ContainsKey(r.Key) ? Names[r.Key] : r.Key, r.Value.ToString("0.0000", En));
            lblInfo.Text = "عدد العملات: " + day.Rates.Count + " | تاريخ البيانات: " + day.Date.ToString("yyyy-MM-dd", En);
        }

        private void btnImport_Click(object sender, EventArgs e)
        {
            using (var dlg = new OpenFileDialog { Filter = "JSON|*.json", Multiselect = true })
            {
                if (dlg.ShowDialog() != DialogResult.OK) return;
                foreach (var file in dlg.FileNames)
                {
                    try { archive.Import(file); }
                    catch (Exception ex) { Msg("تعذر قراءة " + file + "\n" + ex.Message); }
                }
                FillDates();
            }
        }
    }
}
