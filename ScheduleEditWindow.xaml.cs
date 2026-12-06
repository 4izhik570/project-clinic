using Npgsql;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace MIS_Clinic
{
    /// <summary>
    /// Логика взаимодействия для ScheduleEditWindow.xaml
    /// </summary>
    public partial class ScheduleEditWindow : Window
    {
        private string ConnString = System.Configuration.ConfigurationManager.ConnectionStrings["MyConnection"].ConnectionString;

        public class ComboItem
        {
            public int Id { get; set; }
            public string Name { get; set; }
        }

        private readonly int _empId;
        private readonly int _dayId;
        private int? _scheduleId;
        //private int? _statusId;

        /// <summary>true, если пользователь сохранил или удалил запись.</summary>
        public bool Changed { get; private set; }

        public ScheduleEditWindow(int empId, string empFio, int dayId, string dayName)
        {
            InitializeComponent();
            _empId = empId;
            _dayId = dayId;

            TxtEmp.Text = empFio;
            TxtDay.Text = dayName;

            CmbStatus.SelectionChanged += CmbStatus_SelectionChanged;
            LoadStatuses();
            LoadExisting();
        }

        private void LoadStatuses()
        {
            var list = new List<ComboItem>();
            using var conn = new NpgsqlConnection(ConnString);
            conn.Open();
            using var cmd = new NpgsqlCommand("SELECT ID, name FROM status ORDER BY ID", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(new ComboItem { Id = r.GetInt32(0), Name = r.GetString(1) });
            CmbStatus.ItemsSource = list;
        }

        private void LoadExisting()
        {
            using var conn = new NpgsqlConnection(ConnString);
            conn.Open();
            using var cmd = new NpgsqlCommand(@"
        SELECT s.ID, s.workfrom, s.workto, s.statusID, st.name
        FROM schedule s
        LEFT JOIN status st ON st.ID = s.statusID
        WHERE s.empID = @e AND s.dayweekID = @d", conn);
            cmd.Parameters.AddWithValue("@e", _empId);
            cmd.Parameters.AddWithValue("@d", _dayId);

            using var r = cmd.ExecuteReader();
            if (r.Read())
            {
                _scheduleId = r.GetInt32(0);
                CmbStatus.SelectedValue = r.GetInt32(3);

                string statusName = r.IsDBNull(4) ? null : r.GetString(4);
                bool hideTime = statusName == "болеет" || statusName == "в отпуске";

                if (hideTime)
                {
                    TxtWorkFrom.Text = "";
                    TxtWorkTo.Text = "";
                    TxtWorkFrom.IsEnabled = false;
                    TxtWorkTo.IsEnabled = false;
                }
                else
                {
                    TxtWorkFrom.Text = r.GetTimeSpan(1).ToString(@"hh\:mm");
                    TxtWorkTo.Text = r.GetTimeSpan(2).ToString(@"hh\:mm");
                }
            }
            else
            {
                TxtWorkFrom.Text = "09:00";
                TxtWorkTo.Text = "18:00";
                if (CmbStatus.Items.Count > 0)
                    CmbStatus.SelectedIndex = 0;
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (CmbStatus.SelectedValue == null)
            {
                MessageBox.Show("Выберите статус.");
                return;
            }

            string statusName = (CmbStatus.SelectedItem as ComboItem)?.Name;
            bool noTime = statusName == "болеет" || statusName == "в отпуске";

            TimeSpan wf = default, wt = default;

            if (!noTime)
            {
                if (!TimeSpan.TryParse(TxtWorkFrom.Text, out wf) ||
                    !TimeSpan.TryParse(TxtWorkTo.Text, out wt))
                {
                    MessageBox.Show("Неверный формат времени. Ожидается ЧЧ:ММ.");
                    return;
                }
                if (wf >= wt)
                {
                    MessageBox.Show("Время начала должно быть меньше времени окончания.");
                    return;
                }
            }

            try
            {
                using var conn = new NpgsqlConnection(ConnString);
                conn.Open();

                if (_scheduleId.HasValue)
                {
                    // Если статус «болеет»/«в отпуске» — обнуляем время
                    if (noTime)
                    {
                        using var cmd = new NpgsqlCommand(@"
                    UPDATE schedule
                    SET workfrom = '00:00', workto = '00:00', statusID = @st
                    WHERE ID = @id", conn);
                        cmd.Parameters.AddWithValue("@st", (int)CmbStatus.SelectedValue);
                        cmd.Parameters.AddWithValue("@id", _scheduleId.Value);
                        cmd.ExecuteNonQuery();
                    }
                    else
                    {
                        using var cmd = new NpgsqlCommand(@"
                    UPDATE schedule
                    SET workfrom = @wf, workto = @wt, statusID = @st
                    WHERE ID = @id", conn);
                        cmd.Parameters.AddWithValue("@wf", wf);
                        cmd.Parameters.AddWithValue("@wt", wt);
                        cmd.Parameters.AddWithValue("@st", (int)CmbStatus.SelectedValue);
                        cmd.Parameters.AddWithValue("@id", _scheduleId.Value);
                        cmd.ExecuteNonQuery();
                    }
                }
                else
                {
                    // INSERT
                    using var cmd = new NpgsqlCommand(@"
                INSERT INTO schedule (empID, dayweekID, workfrom, workto, statusID)
                VALUES (@e, @d, @wf, @wt, @st)
                RETURNING ID", conn);
                    cmd.Parameters.AddWithValue("@e", _empId);
                    cmd.Parameters.AddWithValue("@d", _dayId);
                    cmd.Parameters.AddWithValue("@wf", noTime ? TimeSpan.Zero : wf);
                    cmd.Parameters.AddWithValue("@wt", noTime ? TimeSpan.Zero : wt);
                    cmd.Parameters.AddWithValue("@st", (int)CmbStatus.SelectedValue);
                    _scheduleId = (int)cmd.ExecuteScalar();
                }

                Changed = true;
                DialogResult = true;
                Close();
            }
            catch (PostgresException ex) when (ex.SqlState == "23505")
            {
                MessageBox.Show("У этого врача уже есть запись на этот день.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}");
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (!_scheduleId.HasValue)
            {
                DialogResult = false;
                Close();
                return;
            }
            if (MessageBox.Show("Удалить запись графика?", "Подтверждение",
                    MessageBoxButton.YesNo) != MessageBoxResult.Yes) return;

            try
            {
                using var conn = new NpgsqlConnection(ConnString);
                conn.Open();
                using var cmd = new NpgsqlCommand("DELETE FROM schedule WHERE ID = @id", conn);
                cmd.Parameters.AddWithValue("@id", _scheduleId.Value);
                cmd.ExecuteNonQuery();

                Changed = true;
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления: {ex.Message}");
            }
        }

        private void CmbStatus_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CmbStatus.SelectedItem is not ComboItem item) return;

            bool hideTime = item.Name == "болеет" || item.Name == "в отпуске";

            TxtWorkFrom.IsEnabled = !hideTime;
            TxtWorkTo.IsEnabled = !hideTime;

            if (hideTime)
            {
                TxtWorkFrom.Text = "";
                TxtWorkTo.Text = "";
            }
            else if (string.IsNullOrWhiteSpace(TxtWorkFrom.Text))
            {
                // вернули «работает» — подставляем значения по умолчанию
                TxtWorkFrom.Text = "09:00";
                TxtWorkTo.Text = "18:00";
            }
        }
    }
}
