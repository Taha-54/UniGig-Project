using System;
using System.Windows.Forms;
using UniGig3.UI;

namespace UniGig3
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Start with the new Login Form
            Application.Run(new UniGig3.UI.LoginForm());
        }
    }
}