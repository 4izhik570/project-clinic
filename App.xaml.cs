using System.Configuration;
using System.Data;
using System.Windows;

namespace MIS_Clinic
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;
            var loginWindow = new LoginWindow();
            loginWindow.Show();
        }
    }

}
