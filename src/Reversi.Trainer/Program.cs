using System;
using System.Windows.Forms;

namespace Reversi.Trainer
{
    /// <summary>
    /// Entry point of the trainer application.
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
