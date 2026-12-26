using CommunityToolkit.Mvvm.Input;
using Microsoft.Win32;
using MIS_Clinic.ViewModelsMVVM;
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
    public partial class ReportsWindow : Window
    {
        private readonly ReportsViewModel _vm;

        public ReportsWindow()
        {
            InitializeComponent();
            _vm = new ReportsViewModel();
            DataContext = _vm;
        }
    }
}
