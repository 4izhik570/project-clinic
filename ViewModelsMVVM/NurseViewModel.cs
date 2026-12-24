using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MIS_Clinic.ModelsMVVM;
using System.Collections.ObjectModel;

namespace MIS_Clinic.ViewModelsMVVM
{
    public partial class NurseViewModel : ObservableObject
    {
        private readonly INurseService _nurseService;
        private readonly int? _empId;

        public string NurseFio { get; }
        public ObservableCollection<NursePatientItem> Patients { get; } = new();
        public ObservableCollection<NurseProcedureItem> Procedures { get; } = new();

        [ObservableProperty]
        private NursePatientItem _selectedPatient;

        [ObservableProperty]
        private NurseProcedureItem _selectedProcedure;

        public NurseViewModel(string nurseFio, int? empId, INurseService nurseService)
        {
            NurseFio = nurseFio;
            _empId = empId;
            _nurseService = nurseService;
            LoadPatients();
        }

        public NurseViewModel(string nurseFio, int? empId)
            : this(nurseFio, empId, new NurseService()) { }

        private void LoadPatients()
        {
            Patients.Clear();
            foreach (var p in _nurseService.GetPatientsWithProcedures())
                Patients.Add(p);
        }

        partial void OnSelectedPatientChanged(NursePatientItem value)
        {
            Procedures.Clear();
            if (value == null) return;
            foreach (var proc in _nurseService.GetProceduresForVisit(value.VisitScheduleId))
                Procedures.Add(proc);
        }

        [RelayCommand]
        private void MarkDone()
        {
            if (SelectedProcedure == null)
            {
                System.Windows.MessageBox.Show("Выберите назначенную процедуру.");
                return;
            }
            if (!_empId.HasValue)
            {
                System.Windows.MessageBox.Show(
                    "Учётная запись медсестры не привязана к сотруднику (emp). " +
                    "Обратитесь к администратору.");
                return;
            }
            try
            {
                _nurseService.MarkProcedureDone(SelectedProcedure.CaseofId, _empId);
                // Обновляем список назначений
                int visitId = SelectedPatient.VisitScheduleId;
                Procedures.Clear();
                foreach (var proc in _nurseService.GetProceduresForVisit(visitId))
                    Procedures.Add(proc);

                // Если больше нет назначений у пациента — убираем из списка
                if (Procedures.Count == 0)
                {
                    var patient = SelectedPatient;
                    SelectedPatient = null;
                    Patients.Remove(patient);
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }
    }
}