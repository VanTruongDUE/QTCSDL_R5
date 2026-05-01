using System;
using System.Windows.Forms;
using TasohaDesktopApp.Forms.Auth;

namespace TasohaDesktopApp
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new LoginForm());
        }
    }
}
