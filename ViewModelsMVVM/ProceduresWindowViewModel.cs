using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Windows.Documents;
using MIS_Clinic.ModelsMVVM;

namespace MIS_Clinic.ViewModelsMVVM
{
    public partial class ProceduresWindowViewModel : ObservableObject
    {
        private readonly ICaseofService _caseofService;
        private readonly VisitItem _visit;

        public ObservableCollection<CaseofItem> AssignedProcedures { get; } = new();
        public ObservableCollection<TypeCaseItem> TypeCases { get; } = new();

        [ObservableProperty]
        private TypeCaseItem _selectedTypeCase;

        [ObservableProperty]
        private int _quantity = 1;

        [ObservableProperty]
        private CaseofItem _selectedAssigned;

        public ProceduresWindowViewModel(VisitItem visit, ICaseofService caseofService)
        {
            _visit = visit;
            _caseofService = caseofService;
            LoadTypeCases();
            LoadAssigned();
        }

        private void LoadTypeCases()
        {
            TypeCases.Clear();
            foreach (var t in _caseofService.GetTypeCases())
                TypeCases.Add(t);
        }

        private void LoadAssigned()
        {
            AssignedProcedures.Clear();
            foreach (var c in _caseofService.GetCaseofByVisit(_visit.VisitScheduleId))
                AssignedProcedures.Add(c);
        }

        [RelayCommand]
        private void AddProcedure()
        {
            if (SelectedTypeCase == null || Quantity <= 0)
                return;

            _caseofService.AddCaseof(_visit.VisitScheduleId, SelectedTypeCase.Id, Quantity);
            LoadAssigned();
        }

        [RelayCommand]
        private void UpdateProcedure()
        {
            if (SelectedAssigned == null || SelectedTypeCase == null || Quantity <= 0)
                return;

            _caseofService.UpdateCaseof(SelectedAssigned.Id, SelectedTypeCase.Id, Quantity);
            LoadAssigned();
        }

        [RelayCommand]
        private void DeleteProcedure()
        {
            if (SelectedAssigned == null)
                return;

            _caseofService.DeleteCaseof(SelectedAssigned.Id);
            LoadAssigned();
        }
    }
}