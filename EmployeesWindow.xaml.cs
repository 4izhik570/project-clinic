using MIS_Clinic.ModelsMVVM;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
    public partial class EmployeesWindow : Window
    {
        private readonly EmployeeViewModel _vm;

        public EmployeesWindow()
        {
            InitializeComponent();

            _vm = new EmployeeViewModel();
            DataContext = _vm;
        }
    }
}
