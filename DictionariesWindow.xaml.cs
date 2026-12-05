using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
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
    /// Логика взаимодействия для DictionariesWindow.xaml
    /// </summary>
    public partial class DictionariesWindow : Window
    {
        private string ConnString = System.Configuration.ConfigurationManager.ConnectionStrings["MyConnection"].ConnectionString;

        private DataTable _dtSpec, _dtCategory, _dtTypecase, _dtMaindiag, _dtStreet, _dtDayweek, _dtStatus;

        public DictionariesWindow()
        {
            InitializeComponent();
            LoadAll();
        }

        private void LoadAll()
        {
            _dtSpec = LoadTable("spec");
            _dtCategory = LoadTable("category");
            _dtTypecase = LoadTable("typecase");
            _dtMaindiag = LoadTable("maindiag");
            _dtStreet = LoadTable("street");
            _dtDayweek = LoadTable("dayweek");
            _dtStatus = LoadTable("status");

            GridSpec.ItemsSource = _dtSpec.DefaultView;
            GridCategory.ItemsSource = _dtCategory.DefaultView;
            GridTypecase.ItemsSource = _dtTypecase.DefaultView;
            GridMaindiag.ItemsSource = _dtMaindiag.DefaultView;
            GridStreet.ItemsSource = _dtStreet.DefaultView;
            GridDayweek.ItemsSource = _dtDayweek.DefaultView;
            GridStatus.ItemsSource = _dtStatus.DefaultView;
        }

        private DataTable LoadTable(string tableName)
        {
            var dt = new DataTable();
            using var conn = new NpgsqlConnection(ConnString);
            conn.Open();
            using var adapter = new NpgsqlDataAdapter($"SELECT * FROM {tableName} ORDER BY ID", conn);
            adapter.Fill(dt);
            return dt;
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e) => LoadAll();

        private void BtnSaveAll_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                SaveTable("spec", _dtSpec);
                SaveTable("category", _dtCategory);
                SaveTable("typecase", _dtTypecase);
                SaveTable("maindiag", _dtMaindiag);
                SaveTable("street", _dtStreet);
                SaveTable("dayweek", _dtDayweek);
                SaveTable("status", _dtStatus);
                MessageBox.Show("Изменения сохранены.");
                LoadAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}");
            }
        }

        private void SaveTable(string tableName, DataTable dt)
        {
            if (dt == null || dt.GetChanges() == null) return;

            using var conn = new NpgsqlConnection(ConnString);
            conn.Open();

            // SELECT для получения схемы таблицы (чтобы адаптер знал колонки)
            using var adapter = new NpgsqlDataAdapter($"SELECT * FROM {tableName}", conn);

            // Для автоинкрементного ID нужен InsertCommand с RETURNING
            var insert = new NpgsqlCommand(
                $"INSERT INTO {tableName} ({string.Join(",", GetNonIdColumns(dt))}) " +
                $"VALUES ({string.Join(",", GetNonIdColumns(dt).Select(c => "@" + c))}) RETURNING ID", conn);
            foreach (var col in GetNonIdColumns(dt))
                insert.Parameters.Add(new NpgsqlParameter("@" + col, DBNull.Value));

            var delete = new NpgsqlCommand($"DELETE FROM {tableName} WHERE ID = @ID", conn);
            delete.Parameters.Add(new NpgsqlParameter("@ID", DBNull.Value));

            var update = new NpgsqlCommand(
                $"UPDATE {tableName} SET " +
                string.Join(",", GetNonIdColumns(dt).Select(c => $"{c}=@{c}")) +
                " WHERE ID = @ID", conn);
            foreach (var col in GetNonIdColumns(dt))
                update.Parameters.Add(new NpgsqlParameter("@" + col, DBNull.Value));
            update.Parameters.Add(new NpgsqlParameter("@ID", DBNull.Value));

            adapter.InsertCommand = insert;
            adapter.DeleteCommand = delete;
            adapter.UpdateCommand = update;

            using var builder = new NpgsqlCommandBuilder(adapter);
            adapter.Update(dt);
            dt.AcceptChanges();
        }

        private static string[] GetNonIdColumns(DataTable dt) =>
            dt.Columns.Cast<DataColumn>()
              .Where(c => !c.ColumnName.Equals("ID", StringComparison.OrdinalIgnoreCase))
              .Select(c => c.ColumnName)
              .ToArray();
    }
}
