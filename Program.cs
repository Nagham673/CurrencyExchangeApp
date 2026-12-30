using System;
using System.Windows.Forms;

namespace CurrencyExchangeApp
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            var archive = new RateArchive();
            archive.LoadFolder(System.IO.Path.Combine(Application.StartupPath, "Data"));

            // نرجع لشاشة الدخول فقط اذا المستخدم عمل تسجيل خروج
            while (new LoginForm().ShowDialog() == DialogResult.OK)
            {
                var main = new MainForm(archive);
                Application.Run(main);
                if (!main.LoggedOut) break;
            }
        }
    }
}
