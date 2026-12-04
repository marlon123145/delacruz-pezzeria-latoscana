
using PizzeriaLaToscana;
using System;
using System.Windows.Forms;

namespace PizzeriaLaToscana
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }
    }
}
