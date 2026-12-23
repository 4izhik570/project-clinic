using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MIS_Clinic.ModelsMVVM;
using System;
using System.Collections.ObjectModel;

namespace MIS_Clinic.ViewModelsMVVM
{
    public partial class AppointmentInputViewModel : ObservableObject
    {
        private readonly IPatientService _patientService;
        private readonly int _empId;

        public string SlotInfo { get; }

        public ObservableCollection<PatientItem> Patients { get; } = new();

        [ObservableProperty]
        private PatientItem _selectedPatient;

        public event Action<string> RequestCloseWithResult;

        public AppointmentInputViewModel(string dateKey, string timeLabel, int empId, IPatientService patientService)
        {
            _empId = empId;
            _patientService = patientService;
            SlotInfo = $"Слот: {dateKey}, {timeLabel}";
            LoadPatients();
        }

        public AppointmentInputViewModel(string dateKey, string timeLabel, int empId)
            : this(dateKey, timeLabel, empId, new PatientService()) { }

        private void LoadPatients()
        {
            Patients.Clear();
            foreach (var p in _patientService.GetPatientsForDoctor(_empId))
                Patients.Add(p);
        }

        [RelayCommand]
        private void Save()
        {
            if (SelectedPatient == null)
            {
                System.Windows.MessageBox.Show("Выберите пациента из списка.");
                return;
            }

            // Страховочная проверка участка (на случай, если данные изменились)
            bool therapist = _patientService.IsTherapist(_empId);
            if (therapist)
            {
                int? doctorArea = _patientService.GetDoctorArea(_empId);
                int? patientArea = _patientService.GetPatientArea(SelectedPatient.Snils);

                if (!doctorArea.HasValue || !patientArea.HasValue || doctorArea != patientArea)
                {
                    System.Windows.MessageBox.Show(
                        "Участок пациента не совпадает с участком терапевта. Запись невозможна.");
                    return;
                }
            }

            RequestCloseWithResult?.Invoke(SelectedPatient.Snils);
        }

        [RelayCommand]
        private void Cancel()
        {
            RequestCloseWithResult?.Invoke(null);
        }
    }
}