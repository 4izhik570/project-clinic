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
    public partial class NurseWindow : Window
    {
        public NurseWindow(UserSession session)
        {
            InitializeComponent();
            // Предполагаем, что в UserSession есть EmpId (int?) и Fio
            DataContext = new NurseViewModel(session.Fio, session.EmpId);
        }
    }
}
