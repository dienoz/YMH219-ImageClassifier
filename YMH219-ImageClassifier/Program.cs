using System;
using System.Windows.Forms;
using YMH219_ImageClassifier.Forms;

namespace YMH219_ImageClassifier
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new MainForm());
        }
    }
}
