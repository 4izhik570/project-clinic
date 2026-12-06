using Npgsql;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace MIS_Clinic
{
    /// <summary>
    /// Логика взаимодействия для VisitScheduleWindow.xaml
    /// </summary>
    /// 
    public partial class VisitScheduleWindow : Window
    {
        private string ConnString = System.Configuration.ConfigurationManager.ConnectionStrings["MyConnection"].ConnectionString;
        public VisitScheduleWindow()
        {
            InitializeComponent();
            LoadEmps();
            BuildColumns();
        }

        private void LoadEmps()
        {
            var list = new List<ComboItem>();
            using var conn = new NpgsqlConnection(ConnString);
            conn.Open();
            using var cmd = new NpgsqlCommand("SELECT ID, fio FROM emp ORDER BY fio", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(new ComboItem { Id = r.GetInt32(0), Name = r.GetString(1) });
            CmbEmp.ItemsSource = list;
        }

        private class ScheduleDay
        {
            public int ScheduleId { get; set; }
            public int DayweekId { get; set; }
            public TimeSpan WorkFrom { get; set; }
            public TimeSpan WorkTo { get; set; }
            public string StatusName { get; set; }
        }

        private List<ScheduleDay> LoadScheduleForEmp(int empId)
        {
            var list = new List<ScheduleDay>();
            using var conn = new NpgsqlConnection(ConnString);
            conn.Open();
            using var cmd = new NpgsqlCommand(@"
        SELECT s.ID, s.dayweekID, s.workfrom, s.workto, st.name
        FROM schedule s
        LEFT JOIN status st ON st.ID = s.statusID
        WHERE s.empID = @e
        ORDER BY s.dayweekID", conn);
            cmd.Parameters.AddWithValue("@e", empId);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(new ScheduleDay
                {
                    ScheduleId = r.GetInt32(0),
                    DayweekId = r.GetInt32(1),
                    WorkFrom = r.GetTimeSpan(2),
                    WorkTo = r.GetTimeSpan(3),
                    StatusName = r.IsDBNull(4) ? null : r.GetString(4)
                });
            return list;
        }

        private void BtnGenerate_Click(object sender, RoutedEventArgs e)
        {
            if (CmbEmp.SelectedValue is not int empId)
            {
                MessageBox.Show("Выберите врача.");
                return;
            }
            if (DpWeekStart.SelectedDate is not DateTime weekStart)
            {
                MessageBox.Show("Выберите дату начала недели.");
                return;
            }

            // Приводим к понедельнику
            weekStart = StartOfWeek(weekStart, DayOfWeek.Monday);

            var days = LoadScheduleForEmp(empId);
            if (days.Count == 0)
            {
                MessageBox.Show("У врача не задано расписание в поликлинике. " +
                                "Сначала сформируйте его в окне «Расписание».");
                return;
            }

            // Длина слота — 30 минут (можно вынести в настройки)
            var slotSize = TimeSpan.FromMinutes(30);

            int created = 0, skipped = 0;

            using var conn = new NpgsqlConnection(ConnString);
            conn.Open();
            using var tx = conn.BeginTransaction();

            foreach (var day in days)
            {
                // Пропускаем болеет/в отпуске
                if (day.StatusName == "болеет" || day.StatusName == "в отпуске")
                    continue;

                // Конкретная дата: dayweekID = 1 → пн, 2 → вт, ..., 7 → вс
                DateTime date = weekStart.AddDays(day.DayweekId - 1);

                for (var t = day.WorkFrom; t + slotSize <= day.WorkTo; t += slotSize)
                {
                    var vfrom = date.Add(t);
                    var vto = date.Add(t + slotSize);

                    // Проверка дубликата: (empID, vfrom)
                    using (var check = new NpgsqlCommand(@"
                SELECT 1 FROM visitschedule
                WHERE empID = @e AND vfrom = @vf", conn, tx))
                    {
                        check.Parameters.AddWithValue("@e", empId);
                        check.Parameters.AddWithValue("@vf", vfrom);
                        if (check.ExecuteScalar() != null)
                        {
                            skipped++;
                            continue;
                        }
                    }
                        using var ins = new NpgsqlCommand(@"
                INSERT INTO visitschedule (vfrom, vto, empID, scheduleID)
                VALUES (@vf, @vt, @e, @s)
                RETURNING ID", conn, tx);
                        ins.Parameters.AddWithValue("@vf", vfrom);
                        ins.Parameters.AddWithValue("@vt", vto);
                        ins.Parameters.AddWithValue("@e", empId);
                        ins.Parameters.AddWithValue("@s", day.ScheduleId);
                        ins.ExecuteScalar();
                    created++;
                }
            }

            tx.Commit();

            MessageBox.Show($"Создано слотов: {created}, пропущено (уже были): {skipped}.");
            LoadMatrix(empId, weekStart);
        }

        private static DateTime StartOfWeek(DateTime dt, DayOfWeek start)
        {
            int diff = (7 + (dt.DayOfWeek - start)) % 7;
            return dt.Date.AddDays(-diff);
        }
        private void LoadMatrix(int empId, DateTime weekStart)
        {
            weekStart = StartOfWeek(weekStart, DayOfWeek.Monday);
            DateTime weekEnd = weekStart.AddDays(7);

            // 1. Загружаем слоты на неделю
            var slots = new List<(DateTime VFrom, DateTime VTo, int Id, string PatientFio)>();

            using (var conn = new NpgsqlConnection(ConnString))
            {
                conn.Open();
                using var cmd = new NpgsqlCommand(@"
            SELECT v.ID, v.vfrom, v.vto, p.fio
            FROM visitschedule v
            LEFT JOIN patient p ON p.snils = v.patientsnils
            WHERE v.empID = @e
              AND v.vfrom >= @from AND v.vfrom < @to
            ORDER BY v.vfrom", conn);
                cmd.Parameters.AddWithValue("@e", empId);
                cmd.Parameters.AddWithValue("@from", weekStart);
                cmd.Parameters.AddWithValue("@to", weekEnd);
                using var r = cmd.ExecuteReader();
                while (r.Read())
                    slots.Add((
                        r.GetDateTime(1),
                        r.GetDateTime(2),
                        r.GetInt32(0),
                        r.IsDBNull(3) ? null : r.GetString(3)
                    ));
            }

            // 2. Собираем уникальные даты (столбцы)
            var dates = slots.Select(s => s.VFrom.Date).Distinct().OrderBy(d => d).ToList();

            // 3. Собираем уникальные времена слотов (строки) — по времени начала
            var times = slots.Select(s => s.VFrom.TimeOfDay).Distinct().OrderBy(t => t).ToList();

            // 4. Строим строки
            var rows = new List<SlotRow>();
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
                    if (slot.VFrom != default)
                    {
                        row.Cells[key] = new SlotCell
                        {
                            VisitScheduleId = slot.Id,
                            PatientFio = slot.PatientFio
                        };
                    }
                }
                rows.Add(row);
            }

            // 5. Сохраняем даты для генерации колонок
            _dates = dates.Select(d => d.ToString("dd.MM.yyyy")).ToList();
            _slotTimes = times;

            BuildColumns();
            GridSlots.ItemsSource = rows;
        }
        private List<string> _dates = new();
        private List<TimeSpan> _slotTimes = new();

        private void BuildColumns()
        {
            GridSlots.Columns.Clear();

            // Колонка времени
            GridSlots.Columns.Add(new DataGridTextColumn
            {
                Header = "Время",
                Binding = new Binding(nameof(SlotRow.TimeLabel)),
                Width = new DataGridLength(110)
            });

            // Колонка на каждую дату
            foreach (var dateKey in _dates)
            {
                var template = BuildSlotCellTemplate(dateKey);
                GridSlots.Columns.Add(new DataGridTemplateColumn
                {
                    Header = dateKey,
                    CellTemplate = template,
                    Width = new DataGridLength(1, DataGridLengthUnitType.Star)
                });
            }
        }

        private DataTemplate BuildSlotCellTemplate(string dateKey)
        {
            // DataContext шаблона — SlotRow, поэтому биндимся через индексатор [dateKey]
            string xaml = $@"
<DataTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'
              xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'>
    <TextBlock Text='{{Binding [{dateKey}]}}'
               Padding='4,2'
               HorizontalAlignment='Stretch'
               VerticalAlignment='Stretch'
               TextAlignment='Center'>
        <TextBlock.Style>
            <Style TargetType='TextBlock'>
                <Setter Property='Background' Value='Transparent'/>
                <Style.Triggers>
                    <DataTrigger Binding='{{Binding [{dateKey}].IsBusy}}' Value='True'>
                        <Setter Property='Background' Value='LightBlue'/>
                        <Setter Property='FontWeight' Value='Bold'/>
                    </DataTrigger>
                    <DataTrigger Binding='{{Binding [{dateKey}]}}' Value='{{x:Null}}'>
                        <Setter Property='Background' Value='LightGray'/>
                    </DataTrigger>
                </Style.Triggers>
            </Style>
        </TextBlock.Style>
    </TextBlock>
</DataTemplate>";

            return (DataTemplate)XamlReader.Parse(xaml);
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            if (CmbEmp.SelectedValue is not int empId) return;
            if (DpWeekStart.SelectedDate is not DateTime weekStart) return;
            LoadMatrix(empId, weekStart);
        }
    }
}
