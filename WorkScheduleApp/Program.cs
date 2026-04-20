using System;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

namespace WorkScheduleApp
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Global.LoadSettings(Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "settings.txt"));
            Global.InitializeData();
            Application.Run(new CoreForm());
        }
    }
}