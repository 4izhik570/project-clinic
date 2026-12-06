using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace MIS_Clinic
{
    /// <summary>
    /// Логика взаимодействия для AppointmentInputWindow.xaml
    /// </summary>
    public partial class AppointmentInputWindow : Window
    {
        public string Snils { get; private set; }

        public AppointmentInputWindow(string dateKey, string timeLabel)
        {
            InitializeComponent();
            TxtSlotInfo.Text = $"Слот: {dateKey}, {timeLabel}";
        }
        private void BtnOk_Click(object sender, RoutedEventArgs e)
        {
            string s = TxtSnils.Text.Trim();

            if (s.Length != 14)
            {
                MessageBox.Show("СНИЛС должен содержать 14 символов.");
                return;
            }

            Snils = s;
            DialogResult = true;
            Close();
        }
    }
}
