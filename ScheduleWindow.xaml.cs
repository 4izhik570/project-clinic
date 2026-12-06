using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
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
    /// Логика взаимодействия для ScheduleWindow.xaml
    /// </summary>
    public partial class ScheduleWindow : Window
    {
        public class ScheduleCell
        {
            public string Text { get; set; }
            public string StatusName { get; set; } // "болеет", "работает", "в отпуске"
            public ScheduleCell(string text, string status) { 
                Text = text;
                StatusName = status;
            }
            public override string ToString() => Text; // для отображения в DataGrid
        }
        private string ConnString = System.Configuration.ConfigurationManager.ConnectionStrings["MyConnection"].ConnectionString;

        // Для быстрого доступа из обработчика двойного клика
        private List<(int Id, string Name)> _days = new();
        private Dictionary<string, int> _empIdByFio = new();

        public ScheduleWindow()
        {
            InitializeComponent();
            LoadSchedule();
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e) => LoadSchedule();

        private void LoadSchedule()
        {
            GridScheduleMatrix.ItemsSource = BuildScheduleMatrix().DefaultView;
        }

        private DataTable BuildScheduleMatrix()
        {
            var dt = new DataTable();
            dt.Columns.Add("Fio", typeof(string));

            _days = new List<(int Id, string Name)>();
            using (var conn = new NpgsqlConnection(ConnString))
            {
                conn.Open();
                using var cmd = new NpgsqlCommand("SELECT ID, name FROM dayweek ORDER BY ID", conn);
                using var r = cmd.ExecuteReader();
                while (r.Read())
                    _days.Add((r.GetInt32(0), r.GetString(1)));
            }
            foreach (var d in _days)
                dt.Columns.Add(d.Name, typeof(ScheduleCell)); // теперь тип — ScheduleCell

            _empIdByFio.Clear();
            // ключ: (empId, fio), значение: словарь dayId -> ScheduleCell
            var rows = new Dictionary<(int EmpId, string Fio), Dictionary<int, ScheduleCell>>();

            using (var conn = new NpgsqlConnection(ConnString))
            {
                conn.Open();
                // Добавили t.name AS status_name в выборку
                using var cmd = new NpgsqlCommand(@"
            SELECT e.ID, e.fio, s.dayweekID, s.workfrom, s.workto, t.name AS status_name
            FROM emp e
            LEFT JOIN schedule s ON s.empID = e.ID
            LEFT JOIN status t ON s.statusID = t.ID
            ORDER BY e.fio, s.dayweekID", conn);
                using var r = cmd.ExecuteReader();
                while (r.Read())
                {
                    int empId = r.GetInt32(0);
                    string fio = r.GetString(1);
                    var key = (empId, fio);

                    if (!rows.ContainsKey(key))
                        rows[key] = new Dictionary<int, ScheduleCell>();
                    _empIdByFio[fio] = empId;

                    if (!r.IsDBNull(2)) // dayweekID не NULL
                    {
                        int dayId = r.GetInt32(2);
                        var wf = r.GetTimeSpan(3);
                        var wt = r.GetTimeSpan(4);
                        string statusName = r.IsDBNull(5) ? null : r.GetString(5);

                        bool hideTimeB = statusName == "болеет";

                        bool hideTimeO = statusName == "в отпуске";

                        string timeTextB = "БОЛЕЕТ";

                        string timeTextO = "ОТПУСК";

                        if (hideTimeB)
                        {
                            rows[key][dayId] = new ScheduleCell(timeTextB, statusName);
                        }
                        if (hideTimeO)
                        {
                            rows[key][dayId] = new ScheduleCell(timeTextO, statusName);
                        }
                        if (!hideTimeB && !hideTimeO)
                        {
                            rows[key][dayId] = new ScheduleCell($"{wf:hh\\:mm}–{wt:hh\\:mm}", statusName);
                        }
                    }
                }
            }

            foreach (var ((empId, fio), byDay) in rows)
            {
                var row = dt.NewRow();
                row["Fio"] = fio;
                foreach (var d in _days)
                {
                    if (byDay.TryGetValue(d.Id, out var cell))
                    {
                        row[d.Name] = cell;      
                    }
                    else
                    {
                        row[d.Name] = new ScheduleCell("—", null); // без статуса
                    }
                }
                dt.Rows.Add(row);
            }

            return dt;
        }

        private void GridScheduleMatrix_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            // Определяем, по какой ячейке кликнули
            if (GridScheduleMatrix.CurrentCell.Column == null) return;

            var column = GridScheduleMatrix.CurrentCell.Column;
            int colIndex = GridScheduleMatrix.Columns.IndexOf(column);
            if (colIndex <= 0) return; // 0 — колонка Fio, её не редактируем

            // Строка
            if (GridScheduleMatrix.CurrentItem is not DataRowView rowView) return;
            string fio = rowView["Fio"]?.ToString();
            if (string.IsNullOrEmpty(fio) || !_empIdByFio.TryGetValue(fio, out int empId)) return;

            // День недели — по индексу колонки (colIndex - 1, т.к. 0 — Fio)
            var day = _days[colIndex - 1];

            var edit = new ScheduleEditWindow(empId, fio, day.Id, day.Name)
            {
                Owner = this
            };
            edit.ShowDialog();

            if (edit.Changed)
                LoadSchedule();
        }

    }
}
