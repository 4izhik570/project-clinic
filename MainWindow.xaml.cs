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
using static System.Collections.Specialized.BitVector32;

namespace MIS_Clinic
{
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
            AdminMenu.Visibility = Visibility.Collapsed;
            DoctorMenu.Visibility = Visibility.Collapsed;
            OperatorMenu.Visibility = Visibility.Collapsed;
            ManagerMenu.Visibility = Visibility.Collapsed;
            NurseMenu.Visibility = Visibility.Collapsed;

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
                case "руководитель":
                    ManagerMenu.Visibility = Visibility.Visible;
                    break;
                case "медсестра":
                    NurseMenu.Visibility= Visibility.Visible;
                    break;
            }
        }

        // Обработчик кнопки "Ведение справочников"
        private void BtnDictionaries_Click(object sender, RoutedEventArgs e)
        {
            DictionariesWindow win = new DictionariesWindow();
            win.ShowDialog();
        }

        // Обработчик кнопки "Формирование расписания поликлиники"
        private void BtnSchedule_Click(object sender, RoutedEventArgs e)
        {
            ScheduleWindow win = new ScheduleWindow();
            win.ShowDialog();
        }
        // Обработчик кнопки "Формирование расписания приёма"
        private void BtnVisitSchedule_Click(object sender, RoutedEventArgs e)
        {
            VisitScheduleWindow win = new VisitScheduleWindow();
            win.ShowDialog();
        }
        // Обработчик кнопки "Запись на приём"
        private void BtnAppointment_Click(object sender, RoutedEventArgs e)
        {
            AppointmentWindow win = new AppointmentWindow();
            win.ShowDialog();
        }
        // Обработчик кнопки "Ведение справочника врачей"
        private void BtnDictEmployees_Click(object sender, RoutedEventArgs e)
        {
            EmployeesWindow win = new EmployeesWindow();
            win.ShowDialog();
        }
        // Обработчик кнопки "Мои записи"
        private void BtnMyVisits_Click(object sender, RoutedEventArgs e)
        {
            if (_currentUser.EmpId is int empId)
            {
                DoctorWindow win = new DoctorWindow(empId, _currentUser.Fio);
                win.ShowDialog();
            }
        }

        private void BtnMorbidityReport_Click(object sender, RoutedEventArgs e)
        {
            ReportsWindow win = new ReportsWindow();
            win.ShowDialog();
        }

        private void BtnNurseProcedures_Click(object sender, RoutedEventArgs e)
        {
            var win = new NurseWindow(_currentUser);
            win.ShowDialog();
        }
    }
}