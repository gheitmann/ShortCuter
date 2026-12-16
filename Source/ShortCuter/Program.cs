using System;
using System.Windows.Forms;

namespace ShortCuter
{
    static class Program
    {
        [STAThread]
        static void Main()                                                                   //Punto di ingresso principale dell'applicazione (.exe) --> per test GUI di configurazione
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Configuration.ShortCuterConfig());
        }
    }
}
