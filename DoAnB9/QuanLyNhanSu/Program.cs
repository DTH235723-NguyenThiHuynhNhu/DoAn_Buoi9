using QuanLyNhanSu.Forms;
using ClosedXML.Excel;
using QuanLyNhanSu.Data;
using QuanLyNhanSu.Reports;

namespace QuanLyNhanSu
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            // Seed the database with a default admin account
            using (var context = new QLNSDbContext())
            {
                QLNSDbContext.Seed(context);
            }

            Application.Run(new frmMain ());
        }
    }
}