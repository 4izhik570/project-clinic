using MIS_Clinic.ModelsMVVM;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MIS_Clinic.ModelsMVVM;
using System.Collections.ObjectModel;

namespace MIS_Clinic.ViewModelsMVVM
{
    public partial class AppointmentViewModel : ObservableObject
    {
        private readonly IAppointmentService _appointmentService;
        private readonly IPatientService _patientService;

        public ObservableCollection<ComboItem> Employees { get; } = new();
        public ObservableCollection<SlotRow> Rows { get; } = new();

        [ObservableProperty]
        private ComboItem _selectedEmp;

        [ObservableProperty]
        private DateTime? _weekStart;

        // Даты столбцов (для генерации колонок View)
        public List<string> Dates { get; private set; } = new();

        // Времена строк (для справки)
        public List<TimeSpan> SlotTimes { get; private set; } = new();

        // События для View: запрос на открытие диалога ввода / подтверждения отмены
        public event Action<string, string, int> BookRequested;   // dateKey, timeLabel, empId
        public event Action<int, string, string> CancelRequested; // visitScheduleId, dateKey, timeLabel

        // Результат записи/отмены — View может подписаться, чтобы обновить матрицу
        public event Action DataChanged;

        public AppointmentViewModel() : this(new AppointmentService(), new PatientService()) { }

        public AppointmentViewModel(IAppointmentService appointmentService, IPatientService patientService)
        {
            _appointmentService = appointmentService;
            _patientService = patientService;

            WeekStart = StartOfWeek(DateTime.Today, DayOfWeek.Monday);
            LoadEmployees();
        }

        private static DateTime StartOfWeek(DateTime dt, DayOfWeek start)
        {
            int diff = (7 + (dt.DayOfWeek - start)) % 7;
            return dt.Date.AddDays(-diff);
        }

        private void LoadEmployees()
        {
            Employees.Clear();
            foreach (var e in _appointmentService.GetEmployees())
                Employees.Add(e);
        }

        [RelayCommand]
        private void ShowSchedule()
        {
            if (SelectedEmp == null) return;
            if (WeekStart == null) return;

            var ws = StartOfWeek(WeekStart.Value, DayOfWeek.Monday);
            var we = ws.AddDays(7);

            var slots = _appointmentService.GetSlotsForWeek(SelectedEmp.Id, ws, we);

            var dates = slots.Select(s => s.VFrom.Date).Distinct().OrderBy(d => d).ToList();
            var times = slots.Select(s => s.VFrom.TimeOfDay).Distinct().OrderBy(t => t).ToList();

            Dates = dates.Select(d => d.ToString("dd.MM.yyyy")).ToList();
            SlotTimes = times;

            Rows.Clear();
            foreach (var t in times)
            {
                var row = new SlotRow
                {
                    TimeLabel = $"{t:hh\\:mm}–{(t + TimeSpan.FromMinutes(30)):hh\\:mm}"
                };
                foreach (var d in dates)
                {
                    var key = d.ToString("dd.MM.yyyy");
                    var slot = slots.FirstOrDefault(s => s.VFrom.Date == d && s.VFrom.TimeOfDay == t);
                    if (slot != null)
                    {
                        row.Cells[key] = new SlotCell
                        {
                            VisitScheduleId = slot.VisitScheduleId,
                            PatientSnils = slot.PatientSnils,
                            PatientFio = slot.PatientFio
                        };
                    }
                }
                Rows.Add(row);
            }

            DataChanged?.Invoke(); // View перегенерирует колонки
        }

        // Вызывается View, когда пользователь дважды кликнул по ячейке
        public void HandleDoubleClick(string dateKey, string timeLabel, SlotCell cell)
        {
            if (cell == null) return;

            if (cell.IsBusy)
            {
                CancelRequested?.Invoke(cell.VisitScheduleId, dateKey, timeLabel);
            }
            else
            {
                if (SelectedEmp == null) return;
                BookRequested?.Invoke(dateKey, timeLabel, SelectedEmp.Id);
            }
        }

        // Вызывается View после успешного ввода пациента в AppointmentInputWindow
        public void BookPatient(int visitScheduleId, string snils)
        {
            if (string.IsNullOrWhiteSpace(snils)) return;

            // Проверка существования пациента
            string fio = _appointmentService.GetPatientFio(snils);
            if (fio == null)
            {
                System.Windows.MessageBox.Show(
                    $"Пациент со СНИЛС «{snils}» не найден в базе.");
                return;
            }

            // Проверка участка, если врач — терапевт
            if (SelectedEmp != null && _patientService.IsTherapist(SelectedEmp.Id))
            {
                var doctorArea = _patientService.GetDoctorArea(SelectedEmp.Id);
                var patientArea = _patientService.GetPatientArea(snils);
                if (!doctorArea.HasValue || !patientArea.HasValue || doctorArea != patientArea)
                {
                    System.Windows.MessageBox.Show(
                        "Запись невозможна. Участок пациента не совпадает с участком терапевта (в базе изменился участок прямо во время записи)");
                    return;
                }
            }

            // Проверка, что слот всё ещё свободен (гонка)
            if (!_appointmentService.IsSlotFree(visitScheduleId))
            {
                System.Windows.MessageBox.Show("Слот уже занят другим регистратором. Обновите расписание.");
                ShowSchedule();
                return;
            }

            _appointmentService.BookSlot(visitScheduleId, snils);
            ShowSchedule();
        }

        public void CancelSlot(int visitScheduleId)
        {
            _appointmentService.CancelAppointment(visitScheduleId);
            ShowSchedule();
        }
    }
}