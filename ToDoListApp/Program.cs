using System;
using System.Windows.Forms;
using TodoListApp.Services;

namespace TodoListApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            try
            {
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                
                LogService.LogInfo("Application starting", "Startup");
                Application.Run(new MainForm());
            }
            catch (Exception ex)
            {
                LogService.LogError(ex, "Application Startup");
                MessageBox.Show($"Fatal error: {ex.Message}", "Application Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}