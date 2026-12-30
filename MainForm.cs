using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace CurrencyExchangeApp
{
    public partial class MainForm : RtlForm
    {
        private readonly IRateArchive archive;
        private readonly List<Tuple<string, string>> favorites = new List<Tuple<string, string>>();
        public bool LoggedOut { get; private set; }

        public MainForm(IRateArchive archive)
        {
            InitializeComponent();
            this.archive = archive;
        }

        private void MainForm_Shown(object sender, EventArgs e)
        {
            ShowPage(new HomePage());
            if (archive.Errors.Count > 0) Msg(string.Join("\n", archive.Errors));
        }

        // تعرض أي صفحة داخل pnlContent
        private void ShowPage(PageForm page)
        {
            foreach (Control old in pnlContent.Controls.Cast<Control>().ToList()) old.Dispose();
            page.TopLevel = false;
            page.FormBorderStyle = FormBorderStyle.None;
            page.Dock = DockStyle.Fill;
            lblTitle.Text = page.Title;
            pnlContent.Controls.Add(page);
            page.Show();
        }

        private void OpenConverter(Tuple<string, string> pair)
        {
            if (archive.Latest == null) { Msg("لا توجد أسعار، استورد ملف JSON"); return; }
            ShowPage(new ConverterPage(archive.Latest, favorites, pair));
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            pnlMenu.Width = pnlMenu.Width > 100 ? 60 : 200;
            bool open = pnlMenu.Width > 100;
            foreach (Control c in pnlMenu.Controls)
                if (c != btnMenu) c.Visible = open;
            btnMenu.Text = open ? "☰ القائمة" : "☰";
        }

        private void btnHome_Click(object sender, EventArgs e) { ShowPage(new HomePage()); }
        private void btnRates_Click(object sender, EventArgs e) { ShowPage(new RatesPage(archive)); }
        private void btnConvert_Click(object sender, EventArgs e) { OpenConverter(null); }
        private void btnFav_Click(object sender, EventArgs e) { ShowPage(new FavoritesPage(favorites, OpenConverter)); }
        private void btnHistory_Click(object sender, EventArgs e) { ShowPage(new HistoryPage(archive)); }
        private void btnLogout_Click(object sender, EventArgs e) { favorites.Clear(); LoggedOut = true; Close(); }
    }
}
