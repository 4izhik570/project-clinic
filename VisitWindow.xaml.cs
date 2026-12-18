using MIS_Clinic.ViewModelsMVVM;
using System.Windows;

namespace MIS_Clinic
{
    public partial class VisitWindow : Window
    {
        private readonly VisitWindowViewModel _vm;

        public VisitWindow(VisitWindowViewModel vm)
        {
            InitializeComponent();
            _vm = vm;
            DataContext = _vm;

            _vm.ProceduresRequested += OnProceduresRequested;
        }

        private void OnProceduresRequested(VisitItem visit)
        {
            var proceduresVm = new ProceduresWindowViewModel(visit, _vm.CaseofService);
            var win = new ProceduresWindow(proceduresVm) { Owner = this };
            win.ShowDialog();
        }
    }
}