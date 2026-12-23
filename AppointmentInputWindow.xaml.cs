using MIS_Clinic.ViewModelsMVVM;
using System.Windows;

namespace MIS_Clinic
{
    public partial class AppointmentInputWindow : Window
    {
        public string Snils { get; private set; }

        public AppointmentInputWindow(string dateKey, string timeLabel, int empId)
        {
            InitializeComponent();

            var vm = new AppointmentInputViewModel(dateKey, timeLabel, empId);
            this.DataContext = vm;

            vm.RequestCloseWithResult += (snils) =>
            {
                Snils = snils;
                DialogResult = snils != null;
                Close();
            };
        }
    }
}