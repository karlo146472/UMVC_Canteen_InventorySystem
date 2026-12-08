using System;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Forms;
using UMVC_Canteen_InventorySystem.Forms.ClerkForms;

namespace UMVC_Canteen_InventorySystem
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();

            Application.SetCompatibleTextRenderingDefault(false);

            Application.Run(new ClerkMainForm());
        }
    }
}