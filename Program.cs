using System;
using System.Windows.Forms;
using Kuwento.DataAccess;
using Kuwento.Forms;
using Kuwento.Models;

namespace Kuwento
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            try
            {
                DatabaseSeeder.InitializeDatabase();

                UserAccount guestUser = UserAccount.CreateGuest();
                
                // Pull any new JSON stories uploaded to the public GitHub content/ folder
                DatabaseHelper.SyncContentFromGitHubAsync().GetAwaiter().GetResult();
                Story dailyStory = DatabaseHelper.GetDailyStory();

                Application.Run(new StoryReaderForm(guestUser, dailyStory));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Startup Error:\n{ex.Message}", "Kuwento Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}//comment