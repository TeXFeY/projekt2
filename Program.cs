using System;
using System.Windows.Forms;

namespace projekt1
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            BazaPodataka.UcitajPodatke();
            Application.Run(new LoginForm());
        }
    }
}