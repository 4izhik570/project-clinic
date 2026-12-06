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

namespace MIS_Clinic
{
    /// <summary>
    /// Логика взаимодействия для AppointmentWindow.xaml
    /// </summary>
    /// public partial class AppointmentWindow : Window
    public partial class AppointmentWindow : Window
    {
    private string ConnString = System.Configuration.ConfigurationManager.ConnectionStrings["MyConnection"].ConnectionString;

    private List<string> _dates = new();
    private List<TimeSpan> _slotTimes = new();

    public AppointmentWindow()
    {
        InitializeComponent();
        LoadEmps();
        DpWeekStart.SelectedDate = StartOfWeek(DateTime.Today, DayOfWeek.Monday);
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

    private static DateTime StartOfWeek(DateTime dt, DayOfWeek start)
    {
        int diff = (7 + (dt.DayOfWeek - start)) % 7;
        return dt.Date.AddDays(-diff);
    }

    private void BtnShow_Click(object sender, RoutedEventArgs e)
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
        LoadMatrix(empId, StartOfWeek(weekStart, DayOfWeek.Monday));
    }
        private void LoadMatrix(int empId, DateTime weekStart)
        {
            DateTime weekEnd = weekStart.AddDays(7);

            var slots = new List<(DateTime VFrom, DateTime VTo, int Id, string Snils, string Fio)>();

            using (var conn = new NpgsqlConnection(ConnString))
            {
                conn.Open();
                using var cmd = new NpgsqlCommand(@"
                SELECT v.ID, v.vfrom, v.vto, v.patientsnils, p.fio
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
                        r.IsDBNull(3) ? null : r.GetString(3),
                        r.IsDBNull(4) ? null : r.GetString(4)
                    ));
            }

            var dates = slots.Select(s => s.VFrom.Date).Distinct().OrderBy(d => d).ToList();
            var times = slots.Select(s => s.VFrom.TimeOfDay).Distinct().OrderBy(t => t).ToList();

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
                    var slot = slots.FirstOrDefault(s =>
                        s.VFrom.Date == d && s.VFrom.TimeOfDay == t);
                    if (slot.VFrom != default)
                    {
                        row.Cells[key] = new SlotCell
                        {
                            VisitScheduleId = slot.Id,
                            PatientSnils = slot.Snils,
                            PatientFio = slot.Fio
                        };
                    }
                }
                rows.Add(row);
            }

            _dates = dates.Select(d => d.ToString("dd.MM.yyyy")).ToList();
            _slotTimes = times;

            BuildColumns();
            GridSlots.ItemsSource = rows;
        }
        private void BuildColumns()
        {
            GridSlots.Columns.Clear();

            GridSlots.Columns.Add(new DataGridTextColumn
            {
                Header = "Время",
                Binding = new Binding(nameof(SlotRow.TimeLabel)),
                Width = new DataGridLength(110)
            });

            foreach (var dateKey in _dates)
            {
                GridSlots.Columns.Add(new DataGridTemplateColumn
                {
                    Header = dateKey,
                    CellTemplate = BuildSlotCellTemplate(dateKey),
                    Width = new DataGridLength(1, DataGridLengthUnitType.Star)
                });
            }
        }

        private DataTemplate BuildSlotCellTemplate(string dateKey)
        {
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
        private void GridSlots_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (GridSlots.CurrentCell.Column == null) return;

            int colIndex = GridSlots.Columns.IndexOf(GridSlots.CurrentCell.Column);
            if (colIndex <= 0) return;   // 0 — «Время»

            if (GridSlots.CurrentItem is not SlotRow row) return;

            string dateKey = _dates[colIndex - 1];
            var cell = row[dateKey];
            if (cell == null)
            {
                // Ячейки нет — нет слота, записывать некуда
                return;
            }

            if (cell.IsBusy)
            {
                // Слот занят — предложить отменить запись
                var answer = MessageBox.Show(
                    $"Слот {dateKey} {row.TimeLabel} занят пациентом {cell.PatientFio}.\nОтменить запись?",
                    "Отмена записи",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);
                if (answer != MessageBoxResult.Yes) return;

                CancelAppointment(cell.VisitScheduleId);
                ReloadCurrentMatrix();
                return;
            }

            // Слот свободен — запросить СНИЛС
            var dlg = new AppointmentInputWindow(dateKey, row.TimeLabel)
            {
                Owner = this
            };
            if (dlg.ShowDialog() != true) return;

            string snils = dlg.Snils;
            if (string.IsNullOrWhiteSpace(snils)) return;

            // Проверка пациента
            if (!PatientExists(snils, out string fio))
            {
                MessageBox.Show($"Пациент со СНИЛС «{snils}» не найден в базе.\n" +
                                "Проверьте номер или сначала зарегистрируйте пациента.");
                return;
            }

            // Проверка, что слот всё ещё свободен (гонка)
            if (!IsSlotFree(cell.VisitScheduleId))
            {
                MessageBox.Show("Слот уже занят другим регистратором. Обновите расписание.");
                ReloadCurrentMatrix();
                return;
            }

            // Запись
            BookSlot(cell.VisitScheduleId, snils);
            MessageBox.Show($"Пациент {fio} записан на {dateKey} {row.TimeLabel}.");
            ReloadCurrentMatrix();
        }
        private bool PatientExists(string snils, out string fio)
        {
            fio = null;
            using var conn = new NpgsqlConnection(ConnString);
            conn.Open();
            using var cmd = new NpgsqlCommand(
                "SELECT fio FROM patient WHERE snils = @s", conn);
            cmd.Parameters.AddWithValue("@s", snils);
            using var r = cmd.ExecuteReader();
            if (!r.Read()) return false;
            fio = r.IsDBNull(0) ? null : r.GetString(0);
            return true;
        }

        private bool IsSlotFree(int visitScheduleId)
        {
            using var conn = new NpgsqlConnection(ConnString);
            conn.Open();
            using var cmd = new NpgsqlCommand(
                "SELECT patientsnils FROM visitschedule WHERE ID = @id", conn);
            cmd.Parameters.AddWithValue("@id", visitScheduleId);
            var result = cmd.ExecuteScalar();
            return result == null || result == DBNull.Value;
        }

        private void BookSlot(int visitScheduleId, string snils)
        {
            using var conn = new NpgsqlConnection(ConnString);
            conn.Open();
            using var cmd = new NpgsqlCommand(@"
            UPDATE visitschedule
            SET patientsnils = @s
            WHERE ID = @id AND patientsnils IS NULL", conn);
            cmd.Parameters.AddWithValue("@s", snils);
            cmd.Parameters.AddWithValue("@id", visitScheduleId);
            int affected = cmd.ExecuteNonQuery();
            if (affected == 0)
                throw new InvalidOperationException("Слот уже занят.");
        }

        private void CancelAppointment(int visitScheduleId)
        {
            using var conn = new NpgsqlConnection(ConnString);
            conn.Open();
            using var cmd = new NpgsqlCommand(@"
            UPDATE visitschedule
            SET patientsnils = NULL, maindiagID = NULL
            WHERE ID = @id", conn);
            cmd.Parameters.AddWithValue("@id", visitScheduleId);
            cmd.ExecuteNonQuery();
        }

        private void ReloadCurrentMatrix()
        {
            if (CmbEmp.SelectedValue is int empId && DpWeekStart.SelectedDate is DateTime ws)
                LoadMatrix(empId, StartOfWeek(ws, DayOfWeek.Monday));
        }
    }
}
