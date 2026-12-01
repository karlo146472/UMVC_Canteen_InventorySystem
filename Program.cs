using System;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Forms;

namespace UMVC_Canteen_InventorySystem
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();

            Application.SetCompatibleTextRenderingDefault(false);

            Application.Run(new AdminMainForm());
        }
    }
}