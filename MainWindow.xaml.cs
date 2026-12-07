using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace MIS_Clinic
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private UserSession _currentUser;

        public MainWindow(UserSession user)
        {
            InitializeComponent();
            _currentUser = user;

            // Отображаем ФИО в заголовке и специальном Label
            Title = $"Медицинская система - {_currentUser.Fio} ({_currentUser.RoleName})";
            UserInfoLabel.Content = $"Вы вошли как: {_currentUser.Fio}";

            ConfigureMenuByRole();
        }

        private void ConfigureMenuByRole()
        {
            // Скрываем всё по умолчанию
            AdminMenu.Visibility = Visibility.Collapsed;
            DoctorMenu.Visibility = Visibility.Collapsed;
            OperatorMenu.Visibility = Visibility.Collapsed;

            switch (_currentUser.RoleName?.ToLower())
            {
                case "администратор":
                    AdminMenu.Visibility = Visibility.Visible;
                    break;
                case "врач":
                    DoctorMenu.Visibility = Visibility.Visible;
                    break;
                case "регистратор":
                    OperatorMenu.Visibility = Visibility.Visible;
                    break;
            }
        }

        // Обработчик кнопки "Ведение справочников"
        private void BtnDictionaries_Click(object sender, RoutedEventArgs e)
        {
            DictionariesWindow win = new DictionariesWindow();
            win.ShowDialog();
        }

        // Обработчик кнопки "Расписание"
        private void BtnSchedule_Click(object sender, RoutedEventArgs e)
        {
            ScheduleWindow win = new ScheduleWindow();
            win.ShowDialog();
        }

        private void BtnVisitSchedule_Click(object sender, RoutedEventArgs e)
        {
            VisitScheduleWindow win = new VisitScheduleWindow();
            win.ShowDialog();
        }

        private void BtnAppointment_Click(object sender, RoutedEventArgs e)
        {
            AppointmentWindow win = new AppointmentWindow();
            win.ShowDialog();
        }

        private void BtnDictEmployees_Click(object sender, RoutedEventArgs e)
        {
            EmployeesWindow win = new EmployeesWindow();
            win.ShowDialog();
        }
    }
    public class UserSession
    {
        public int UserId { get; set; }
        public string Login { get; set; }
        public string RoleName { get; set; }
        public string Fio { get; set; }
        public int? EmpId { get; set; } // Если это врач
    }
}