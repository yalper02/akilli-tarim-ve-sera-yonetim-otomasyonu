using System;
using System.Windows.Forms;
using SmartAgri.UI;

namespace SmartAgri.UI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            DevExpress.LookAndFeel.UserLookAndFeel.Default.SetSkinStyle("The Bezier");
            Application.Run(new DashBoardRibbonForm());
        }
    }
}