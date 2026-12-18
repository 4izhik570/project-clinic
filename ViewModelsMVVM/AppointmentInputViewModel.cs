using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Npgsql;
using System;
using System.Collections.ObjectModel;
using System.Windows;

namespace MIS_Clinic
{
    public partial class AppointmentInputViewModel : ObservableObject
    {
        private string ConnString = System.Configuration.ConfigurationManager.ConnectionStrings["MyConnection"].ConnectionString;

        // Свойство для отображения информации о слоте (не меняется — можно просто get)
        public string SlotInfo { get; }

        // Коллекция пациентов
        public ObservableCollection<PatientItem> Patients { get; } = new();

        // Выбранный пациент — [ObservableProperty] сгенерирует публичное свойство SelectedPatient
        [ObservableProperty]
        private PatientItem _selectedPatient;

        // Событие для закрытия окна с результатом (СНИЛС)
        public event Action<string> RequestCloseWithResult;

        public AppointmentInputViewModel(string dateKey, string timeLabel)
        {
            SlotInfo = $"Слот: {dateKey}, {timeLabel}";
            LoadPatients();
        }

        private void LoadPatients()
        {
            using var conn = new NpgsqlConnection(ConnString);
            conn.Open();
            using var cmd = new NpgsqlCommand("SELECT snils, fio FROM patient ORDER BY fio", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                Patients.Add(new PatientItem
                {
                    Snils = r.GetString(0),
                    Fio = r.GetString(1)
                });
            }
        }

        // [RelayCommand] сгенерирует SaveCommand
        [RelayCommand]
        private void Save()
        {
            if (SelectedPatient == null)
            {
                MessageBox.Show("Выберите пациента из списка.");
                return;
            }

            RequestCloseWithResult?.Invoke(SelectedPatient.Snils);
        }

        // [RelayCommand] сгенерирует CancelCommand
        [RelayCommand]
        private void Cancel()
        {
            RequestCloseWithResult?.Invoke(null);
        }
    }
}