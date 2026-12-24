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
        public int? DoctorArea { get; }
        public bool IsTherapist { get; }
        public string DoctorAreaDisplay => IsTherapist
            ? (DoctorArea.HasValue ? DoctorArea.Value.ToString() : "—")
            : "";

        public ObservableCollection<PatientItem> Patients { get; } = new();

        [ObservableProperty]
        private PatientItem _selectedPatient;

        public event Action<string> RequestCloseWithResult;

        // Адрес одной строкой — зависит от SelectedPatient
        public string SelectedPatientAddress =>
            SelectedPatient == null
                ? ""
                : $"{SelectedPatient.StreetName}, д. {SelectedPatient.HouseNum}, кв. {SelectedPatient.FlatNum}";

        // При смене выбранного пациента уведомляем UI, что адрес тоже изменился
        partial void OnSelectedPatientChanged(PatientItem value)
        {
            OnPropertyChanged(nameof(SelectedPatientAddress));
        }

        public AppointmentInputViewModel(string dateKey, string timeLabel, int empId, IPatientService patientService)
        {
            _empId = empId;
            _patientService = patientService;
            SlotInfo = $"Слот: {dateKey}, {timeLabel}";
            IsTherapist = _patientService.IsTherapist(_empId);
            DoctorArea = IsTherapist ? _patientService.GetDoctorArea(_empId) : null;
            LoadPatients();
        }

        public AppointmentInputViewModel(string dateKey, string timeLabel, int empId)
            : this(dateKey, timeLabel, empId, new PatientService()) { }

        private void LoadPatients()
        {
            Patients.Clear();
            foreach (var p in _patientService.GetAllPatients())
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

            // Проверка участка, если врач — терапевт
            bool therapist = _patientService.IsTherapist(_empId);
            if (therapist)
            {
                int? doctorArea = _patientService.GetDoctorArea(_empId);
                int? patientArea = SelectedPatient.AreaId;   // уже загружен в DTO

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