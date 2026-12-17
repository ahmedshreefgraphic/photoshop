using System;
using System.Windows.Forms;

namespace RawDevelopShell
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            try
            {
                Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);
            }
            catch
            {
                // older systems: keep default DPI handling
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.ThreadException += (s, e) => ShowFatal(e.Exception);
            AppDomain.CurrentDomain.UnhandledException += (s, e) => ShowFatal(e.ExceptionObject as Exception);

            try
            {
                Application.Run(new MainForm());
            }
            catch (Exception ex)
            {
                ShowFatal(ex);
            }
        }

        private static void ShowFatal(Exception ex)
        {
            string msg = ex == null ? "خطأ غير معروف" : ex.Message;
            MessageBox.Show("حصل خطأ في البرنامج:\r\n" + msg, "RAW Develop Studio",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
