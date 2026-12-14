using System;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Forms;
using UMVC_Canteen_InventorySystem.Forms.AdminForms;
using UMVC_Canteen_InventorySystem.Repositories;

namespace UMVC_Canteen_InventorySystem
{
    internal static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            Application.EnableVisualStyles();

            Application.SetCompatibleTextRenderingDefault(false);

#if DEBUG
            if (Array.IndexOf(args, "--preview-admin-inventory") >= 0)
            {
                Application.Run(new AdminMainForm(inventoryPreview: true));
                return;
            }
#endif

            if (Array.IndexOf(args, "--setup-admin") >= 0)
            {
                try
                {
                    if (!CanteenStore.NeedsAdministrator())
                        throw new InvalidOperationException("An active administrator already exists.");
                    using (var dialog = new CreateUserAccount(true))
                    {
                        if (dialog.ShowDialog() != DialogResult.OK) return;
                        CanteenStore.CreateAccount(dialog.FirstName, dialog.MiddleName, dialog.LastName,
                            dialog.WorkEmail, CanteenStore.Admin,
                            dialog.InitialPassword, firstAdmin: true);
                    }
                }
                catch (Exception exception)
                {
                    MessageBox.Show(exception.Message, "Administrator setup", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            Application.Run(new LoginForm());
        }
    }
}
