using System;
using System.Windows.Forms;

namespace ProcessPlugins.XtremeMenuEditor
{
    static class Program
    {
        [STAThread]
        static void Main()                                                                   //Punto di ingresso principale dell'applicazione (.exe)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new BHEditor());
        }
    }
}
