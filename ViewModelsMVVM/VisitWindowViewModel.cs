using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MIS_Clinic.ModelsMVVM;
using Npgsql;
using System.Collections.ObjectModel;
namespace MIS_Clinic.ViewModelsMVVM
{
    public partial class VisitWindowViewModel : ObservableObject
    {
        public IVisitService VisitService { get; }
        public ICaseofService CaseofService { get; }
        private readonly VisitItem _visit;

        public string PatientFio => _visit.PatientFio;
        public string PatientSnils => _visit.PatientSnils;
        public string VisitTime => $"{_visit.VFrom:HH:mm}–{_visit.VTo:HH:mm}";

        public ObservableCollection<MainDiagItem> Diagnoses { get; } = new();

        [ObservableProperty]
        private MainDiagItem _selectedDiagnosis;

        [ObservableProperty]
        private MainDiagItem _currentDiagnosis;

        public VisitWindowViewModel(VisitItem visit, IVisitService visitService, ICaseofService caseofService)
        {
            _visit = visit;
            VisitService = visitService;
            CaseofService = caseofService;

            foreach (var d in VisitService.GetDiagnoses())
                Diagnoses.Add(d);

            CurrentDiagnosis = Diagnoses.FirstOrDefault(d => d.Id == visit.MainDiagId);
            SelectedDiagnosis = CurrentDiagnosis;
        }

        [RelayCommand]
        private void SaveDiagnosis()
        {
            if (SelectedDiagnosis == null) return;
            VisitService.SaveDiagnosis(_visit.VisitScheduleId, SelectedDiagnosis.Id);
            CurrentDiagnosis = SelectedDiagnosis;
            _visit.MainDiagId = SelectedDiagnosis.Id;
        }

        // Событие для открытия окна назначений — View подпишется
        public event Action<VisitItem> ProceduresRequested;

        [RelayCommand]
        private void OpenProcedures()
        {
            ProceduresRequested?.Invoke(_visit);
        }
    }
}