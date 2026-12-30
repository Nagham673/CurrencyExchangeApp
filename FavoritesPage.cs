using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace CurrencyExchangeApp
{
    public partial class FavoritesPage : PageForm
    {
        private readonly List<Tuple<string, string>> favorites;
        private readonly Action<Tuple<string, string>> open;
        public override string Title { get { return "التحويلات المفضلة"; } }

        public FavoritesPage(List<Tuple<string, string>> favorites, Action<Tuple<string, string>> open)
        {
            InitializeComponent();
            this.favorites = favorites;
            this.open = open;
            foreach (var f in favorites) dgvFav.Rows.Add(f.Item1, f.Item2);
        }

        private void UseSelected()
        {
            if (dgvFav.CurrentRow != null) open(favorites[dgvFav.CurrentRow.Index]);
        }

        private void btnUse_Click(object sender, EventArgs e) { UseSelected(); }

        private void dgvFav_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // BeginInvoke حتى لا نحذف الجدول أثناء حدث النقر
            if (e.RowIndex >= 0) BeginInvoke(new Action(UseSelected));
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvFav.CurrentRow == null) return;
            int i = dgvFav.CurrentRow.Index;
            favorites.RemoveAt(i);
            dgvFav.Rows.RemoveAt(i);
        }
    }
}
