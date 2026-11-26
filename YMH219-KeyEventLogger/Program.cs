using System;
using System.Windows.Forms;
using YMH219_KeyEventLogger;

namespace YMH219_KeyEventLogger
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1()); 
        }
    }
}