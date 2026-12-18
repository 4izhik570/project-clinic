using MIS_Clinic.ModelsMVVM;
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
    public partial class DoctorWindow : Window
    {
        private readonly DoctorWindowViewModel _vm;

        public DoctorWindow(int empId, string fio)
        {
            InitializeComponent();
            _vm = new DoctorWindowViewModel(empId, fio, new VisitService(), new CaseofService());
            DataContext = _vm;

            _vm.VisitSelected += OnVisitSelected;
        }

        private void OnVisitSelected(VisitItem visit)
        {
            var visitVm = new VisitWindowViewModel(visit, _vm.VisitService,_vm.CaseofService); // сервис берём из DoctorWindowViewModel
            var visitWindow = new VisitWindow(visitVm) { Owner = this };
            visitWindow.ShowDialog();
            _vm.LoadVisitsCommand.Execute(null);
        }
    }
}
