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
using MIS_Clinic.ViewModelsMVVM;

namespace MIS_Clinic
{
    public partial class PatientsWindow : Window
    {
        public PatientsWindow()
        {
            InitializeComponent();
            DataContext = new PatientsViewModel();
        }

        private void GridPatients_BeginningEdit(object sender, DataGridBeginningEditEventArgs e)
        {
            if (e.Column.Header?.ToString() == "СНИЛС")
            {
                if (e.Row.Item is PatientItem p && !string.IsNullOrWhiteSpace(p.Snils))
                    e.Cancel = true;
            }
        }
    }
}