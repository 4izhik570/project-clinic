using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MIS_Clinic.ModelsMVVM;
using Npgsql;
using System.Collections.ObjectModel;
using System.Windows;

namespace MIS_Clinic.ViewModelsMVVM
{
    public partial class PatientsViewModel : ObservableObject
    {
        private readonly IPatientService _service;

        public ObservableCollection<PatientItem> Patients { get; } = new();
        public ObservableCollection<ComboItem> Streets { get; } = new();

        [ObservableProperty]
        private PatientItem _selectedPatient;
        private HashSet<string> _originalSnils = new();

        public PatientsViewModel() : this(new PatientService()) { }

        public PatientsViewModel(IPatientService service)
        {
            _service = service;
            LoadAll();
        }

        private void LoadAll()
        {
            LoadPatients();
            LoadStreets();
        }

        private void LoadStreets()
        {
            Streets.Clear();
            foreach (var s in _service.GetStreets())
                Streets.Add(s);
        }

        [RelayCommand]
        private void Refresh()
        {
            LoadPatients();
        }

        [RelayCommand]
        private void LoadPatients()
        {
            Patients.Clear();
            _originalSnils.Clear();

            var list = _service.GetAllPatients();
            foreach (var p in list)
            {
                Patients.Add(p);
                if (!string.IsNullOrWhiteSpace(p.Snils))
                    _originalSnils.Add(p.Snils.Trim());
            }
        }

        [RelayCommand]
        private void SaveAll()
        {
            try
            {
                if (!_service.SnilsIsValid(SelectedPatient.Snils, out string err))
                    throw new Exception(err);
                foreach (var p in Patients)
                {
                    if (string.IsNullOrWhiteSpace(p.Snils))
                    {
                        if (p.Snils == null) continue;
                        throw new Exception("СНИЛС не может быть пустым.");
                    }

                    string snils = p.Snils.Trim();

                    if (_originalSnils.Contains(snils))
                    {
                        _service.UpdatePatient(p);
                    }
                    else
                    {
                        if (_service.Exists(snils))
                            throw new Exception($"Пациент с СНИЛС {snils} уже существует.");
                        _service.AddPatient(p);
                    }
                }

                MessageBox.Show("Данные успешно сохранены.");
                LoadPatients();
            }
            catch (PostgresException ex) when (ex.SqlState == "23505")
            {
                MessageBox.Show("Пациент с таким СНИЛС уже существует.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}");
            }
        }

        [RelayCommand]
        private void DeleteSelected()
        {
            if (SelectedPatient == null)
            {
                MessageBox.Show("Выберите пациента для удаления.");
                return;
            }

            string snils = SelectedPatient.Snils?.Trim();

            if (string.IsNullOrWhiteSpace(snils) || !_originalSnils.Contains(snils))
            {
                // Новая строка (ещё не в БД) — убираем из коллекции
                Patients.Remove(SelectedPatient);
                return;
            }

            if (MessageBox.Show($"Удалить пациента {SelectedPatient.Fio}?", "Подтверждение",
                    MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
                return;

            try
            {
                _service.DeletePatient(snils);
                Patients.Remove(SelectedPatient);
                _originalSnils.Remove(snils);
                MessageBox.Show("Пациент удален.");
            }
            catch (PostgresException ex) when (ex.SqlState == "23503")
            {
                MessageBox.Show("Нельзя удалить пациента: у него есть записи на приём.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления: {ex.Message}");
            }
        }
    }
}