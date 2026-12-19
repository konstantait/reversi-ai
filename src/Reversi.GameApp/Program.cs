using System;
using System.Windows.Forms;

namespace Reversi.GameApp
{
    /// <summary>
    /// Entry point of the game application.
    /// </summary>
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}
