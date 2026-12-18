using MIS_Clinic;
using System.Windows;
namespace MIS_Clinic
{
    public partial class AppointmentInputWindow : Window
    {
        public string Snils { get; private set; }

        public AppointmentInputWindow(string dateKey, string timeLabel)
        {
            InitializeComponent();

            var vm = new AppointmentInputViewModel(dateKey, timeLabel);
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