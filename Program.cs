using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Masterchef.Services; // DatabaseInitializer sınıfına erişmek için

namespace Masterchef
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // 🛑 HATALI SATIRLAR KALDIRILDI VE STATİK ÇAĞRI İLE DEĞİŞTİRİLDİ 🛑

            // Eski: Services.DatabaseInitializer initializer = new Services.DatabaseInitializer();
            // Eski: initializer.InitializeDatabase();

            // Yeni ve Doğru Çağrı: Statik metot çağrısı
            DatabaseInitializer.InitializeDatabase();

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}