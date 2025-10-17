using OOP_HW_Hamburgerci;
using System;
using System.Windows.Forms;

namespace BurgerHouse.App
{
    internal static class Programs
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.Run(new LoginForm());
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            
        }
    }
}
