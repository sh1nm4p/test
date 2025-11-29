using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ClientlessClientSample
{
    static class Program
    {
        public static MainWindow main;
        
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            main = new MainWindow();
            Application.Run(main);
        }
    }
}
