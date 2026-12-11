using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using CSIEmployeeMonitoringSystem.Forms.Dtr;
using DotNetEnv;

namespace CSIEmployeeMonitoringSystem
{
    static class Program
    {
        public static string xApiKey = "";
        public static string serverUrl = "";
        public static string accessToken = "";
        public static string building = "";
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Env.Load();
            xApiKey = Environment.GetEnvironmentVariable("X_API_KEY");
            serverUrl = Environment.GetEnvironmentVariable("SERVER_URL");
            building = Environment.GetEnvironmentVariable("BUILDING");
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Form loadForm;
            if(Environment.GetEnvironmentVariable("IS_ADMIN")=="false")
            {
                loadForm = new frmDTR();
            } else
            {
                loadForm = new frmMain();
            }
            Application.Run(loadForm);
        }
    }
}
