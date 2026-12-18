using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MIS_Clinic.ModelsMVVM;
using System.Collections.ObjectModel;
namespace MIS_Clinic.ViewModelsMVVM
{
    public partial class DoctorWindowViewModel : ObservableObject
    {
        private readonly int _empId;

        public string DoctorFio { get; }
        public DateTime CurrentDate { get; } = DateTime.Today;

        public ObservableCollection<VisitItem> Visits { get; } = new();

        [ObservableProperty]
        private VisitItem _selectedVisit;

        public IVisitService VisitService { get; }
        public ICaseofService CaseofService { get; }

        public DoctorWindowViewModel(int empId, string fio, IVisitService visitService, ICaseofService caseofService)
        {
            _empId = empId;
            DoctorFio = fio;
            VisitService = visitService;
            CaseofService = caseofService;
            LoadVisits();
        }

        [RelayCommand]
        private void LoadVisits()
        {
            Visits.Clear();
            foreach (var v in VisitService.GetVisitsForDate(_empId, CurrentDate))
                Visits.Add(v);
        }

        // Открытие окна приёма — View подпишется на событие и откроет VisitWindow
        public event Action<VisitItem> VisitSelected;

        [RelayCommand]
        private void OpenVisit(VisitItem visit)
        {
            if (visit == null) return;
            VisitSelected?.Invoke(visit);
        }
    }
}