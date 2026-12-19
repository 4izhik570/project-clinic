using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MIS_Clinic.ModelsMVVM;
using System.Collections.ObjectModel;

namespace MIS_Clinic.ViewModelsMVVM
{
    public partial class DoctorWindowViewModel : ObservableObject
    {
        private readonly IVisitService _visitService;
        private readonly ICaseofService _caseofService;
        private readonly int _empId;

        public string DoctorFio { get; }
        public DateTime CurrentDate { get; } = DateTime.Today;

        public ObservableCollection<VisitItem> Visits { get; } = new();

        public IVisitService VisitService => _visitService;
        public ICaseofService CaseofService => _caseofService;

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(OpenVisitCommand))]
        private VisitItem _selectedVisit;

        public DoctorWindowViewModel(int empId, string fio,
            IVisitService visitService, ICaseofService caseofService)
        {
            _empId = empId;
            DoctorFio = fio;
            _visitService = visitService;
            _caseofService = caseofService;
            LoadVisits();
        }

        [RelayCommand]
        private void LoadVisits()
        {
            Visits.Clear();
            foreach (var v in _visitService.GetVisitsForDate(_empId, CurrentDate))
                Visits.Add(v);
            SelectedVisit = null; // после перезагрузки выбор сбрасываем
        }

        public event Action<VisitItem> VisitSelected;

        [RelayCommand(CanExecute = nameof(CanOpenVisit))]
        private void OpenVisit()
        {
            if (SelectedVisit == null) return;
            VisitSelected?.Invoke(SelectedVisit);
        }

        private bool CanOpenVisit()
        {
            // Кнопка активна только если выбран приём и в нём есть записанный пациент
            return SelectedVisit != null
                && !string.IsNullOrWhiteSpace(SelectedVisit.PatientSnils);
        }
    }
}