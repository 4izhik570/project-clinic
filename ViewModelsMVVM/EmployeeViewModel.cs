using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MIS_Clinic.ModelsMVVM;
using Npgsql;
using System.Collections.ObjectModel;
using System.Windows;

namespace MIS_Clinic.ViewModelsMVVM
{
    public partial class EmployeeViewModel : ObservableObject
    {
        private readonly IEmployeeService _service;

        public ObservableCollection<Employee> Employees { get; } = new();
        public ObservableCollection<ComboItem> Specs { get; } = new();
        public ObservableCollection<ComboItem> Categories { get; } = new();
        public ObservableCollection<ComboItem> SysUsers { get; } = new();

        [ObservableProperty]
        private Employee _selectedEmployee;

        public EmployeeViewModel() : this(new EmployeeService()) { }

        public EmployeeViewModel(IEmployeeService service)
        {
            _service = service;
            LoadAll();
        }

        private void LoadAll()
        {
            LoadEmployees();
            LoadComboBoxData();
        }

        [RelayCommand]
        private void LoadEmployees()
        {
            Employees.Clear();
            foreach (var e in _service.GetEmployees())
                Employees.Add(e);
        }

        private void LoadComboBoxData()
        {
            Specs.Clear();
            foreach (var s in _service.GetSpecs())
                Specs.Add(s);

            Categories.Clear();
            foreach (var c in _service.GetCategories())
                Categories.Add(c);

            SysUsers.Clear();
            foreach (var u in _service.GetSysUsers())
                SysUsers.Add(u);
        }

        [RelayCommand]
        private void Refresh()
        {
            LoadEmployees();
        }

        [RelayCommand]
        private void SaveAll()
        {
            try
            {
                foreach (var emp in Employees)
                {
                    if (string.IsNullOrWhiteSpace(emp.Fio))
                    {
                        if (emp.Id == 0) continue;   // новая пустая строка — пропускаем
                        else throw new Exception("ФИО не может быть пустым.");
                    }

                    _service.SaveEmployee(emp);
                }

                MessageBox.Show("Данные успешно сохранены.");
                LoadEmployees();   // перечитать, чтобы обновить ID и списки
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}");
            }
        }

        [RelayCommand]
        private void DeleteSelected()
        {
            if (SelectedEmployee == null)
            {
                MessageBox.Show("Выберите врача для удаления.");
                return;
            }

            if (SelectedEmployee.Id == 0)
            {
                Employees.Remove(SelectedEmployee);
                return;
            }

            if (MessageBox.Show($"Удалить врача {SelectedEmployee.Fio}?", "Подтверждение",
                    MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
                return;

            try
            {
                _service.DeleteEmployee(SelectedEmployee.Id);
                Employees.Remove(SelectedEmployee);
                MessageBox.Show("Врач удален.");
            }
            catch (PostgresException ex) when (ex.SqlState == "23503")
            {
                MessageBox.Show("Нельзя удалить врача: у него есть расписание или записи на приём. " +
                                "Сначала удалите его расписание.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления: {ex.Message}");
            }
        }
    }
}