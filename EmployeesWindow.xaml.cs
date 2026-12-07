using Npgsql;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
    /// Логика взаимодействия для EmployeesWindow.xaml
    /// </summary>
    public partial class EmployeesWindow : Window
    {
        private string ConnString = System.Configuration.ConfigurationManager.ConnectionStrings["MyConnection"].ConnectionString;

        // Коллекция для привязки к таблице
        private ObservableCollection<Employee> _employees = new();
        public ObservableCollection<ComboItem> SysUsers { get; set; } = new();
        public EmployeesWindow()
        {
            InitializeComponent();
            LoadComboBoxData();
            LoadEmployees();
            DataContext = this;
        }

        // Загрузка справочников для выпадающих списков
        private void LoadComboBoxData()
        {
            using var conn = new NpgsqlConnection(ConnString);
            conn.Open();

            // 1. Специальности
            var specs = new List<ComboItem>();
            using (var cmd = new NpgsqlCommand("SELECT ID, name FROM spec ORDER BY name", conn))
            using (var r = cmd.ExecuteReader())
                while (r.Read()) specs.Add(new ComboItem { Id = r.GetInt32(0), Name = r.GetString(1) });
            ColSpec.ItemsSource = specs;

            // 2. Категории
            var categories = new List<ComboItem>();
            using (var cmd = new NpgsqlCommand("SELECT ID, name FROM category ORDER BY name", conn))
            using (var r = cmd.ExecuteReader())
                while (r.Read()) categories.Add(new ComboItem { Id = r.GetInt32(0), Name = r.GetString(1) });
            ColCategory.ItemsSource = categories;

            // 3. Учетные записи (sysuser) - выводим логин
            SysUsers.Clear();
            using (var cmd = new NpgsqlCommand("SELECT ID, login FROM sysuser ORDER BY login", conn))
            using (var r = cmd.ExecuteReader())
                while (r.Read())
                    SysUsers.Add(new ComboItem { Id = r.GetInt32(0), Name = r.GetString(1) });
        }

        // Загрузка врачей из БД
        private void LoadEmployees()
        {
            _employees.Clear();
            using var conn = new NpgsqlConnection(ConnString);
            conn.Open();

            // Используем LEFT JOIN, чтобы подтянуть названия для отображения (если нужно)
            using var cmd = new NpgsqlCommand(@"
                SELECT e.ID, e.cert_date, e.fio, e.areaID, e.categoryID, e.specID, e.sysuserID,
                       s.name AS spec_name, c.name AS cat_name, u.login AS user_login
                FROM emp e
                LEFT JOIN spec s ON s.ID = e.specID
                LEFT JOIN category c ON c.ID = e.categoryID
                LEFT JOIN sysuser u ON u.ID = e.sysuserID
                ORDER BY e.fio", conn);

            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                _employees.Add(new Employee
                {
                    Id = r.GetInt32(0),
                    CertDate = r.IsDBNull(1) ? null : r.GetDateTime(1),
                    Fio = r.GetString(2),
                    AreaId = r.IsDBNull(3) ? null : r.GetInt32(3),
                    CategoryId = r.IsDBNull(4) ? null : r.GetInt32(4),
                    SpecId = r.IsDBNull(5) ? null : r.GetInt32(5),
                    SysUserId = r.IsDBNull(6) ? null : r.GetInt32(6),
                    SpecName = r.IsDBNull(7) ? "" : r.GetString(7),
                    CategoryName = r.IsDBNull(8) ? "" : r.GetString(8),
                    SysUserLogin = r.IsDBNull(9) ? "" : r.GetString(9)
                });
            }

            GridEmp.ItemsSource = _employees;
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e) => LoadEmployees();

        // Сохранение изменений
        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            // Завершаем редактирование текущих строки и ячейки, чтобы изменения попали в модель
            GridEmp.CommitEdit(DataGridEditingUnit.Cell, true);
            GridEmp.CommitEdit(DataGridEditingUnit.Row, true);

            try
            {
                using var conn = new NpgsqlConnection(ConnString);
                conn.Open();
                using var tx = conn.BeginTransaction();

                // Сохраняем только те строки, которые были изменены или добавлены
                foreach (var emp in _employees)
                {
                    if (string.IsNullOrWhiteSpace(emp.Fio))
                    {
                        if (emp.Id == 0) continue; // Новая пустая строка — игнорируем
                        else throw new Exception("ФИО не может быть пустым."); // Существующая — выдаём ошибку
                    }

                    if (emp.Id == 0) // Новая запись (ID еще нет)
                    {
                        using var cmd = new NpgsqlCommand(@"
                            INSERT INTO emp (cert_date, fio, areaID, categoryID, specID, sysuserID)
                            VALUES (@cert, @fio, @area, @cat, @spec, @sys)
                            RETURNING ID", conn, tx);

                        cmd.Parameters.AddWithValue("@cert", emp.CertDate ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@fio", emp.Fio);
                        cmd.Parameters.AddWithValue("@area", emp.AreaId ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@cat", emp.CategoryId ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@spec", emp.SpecId ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@sys", emp.SysUserId ?? (object)DBNull.Value);

                        emp.Id = (int)cmd.ExecuteScalar();
                    }
                    else // Обновление существующей
                    {
                        using var cmd = new NpgsqlCommand(@"
                            UPDATE emp 
                            SET cert_date = @cert, fio = @fio, areaID = @area, 
                                categoryID = @cat, specID = @spec, sysuserID = @sys
                            WHERE ID = @id", conn, tx);

                        cmd.Parameters.AddWithValue("@cert", emp.CertDate ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@fio", emp.Fio);
                        cmd.Parameters.AddWithValue("@area", emp.AreaId ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@cat", emp.CategoryId ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@spec", emp.SpecId ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@sys", emp.SysUserId ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@id", emp.Id);

                        cmd.ExecuteNonQuery();
                    }
                }

                tx.Commit();
                MessageBox.Show("Данные успешно сохранены.");
                LoadEmployees(); // Перезагружаем, чтобы обновить ID и списки
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}");
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (GridEmp.SelectedItem is not Employee emp)
            {
                MessageBox.Show("Выберите врача для удаления.");
                return;
            }

            if (emp.Id == 0)
            {
                // Это просто новая пустая строка, её можно удалить из памяти
                _employees.Remove(emp);
                return;
            }

            if (MessageBox.Show($"Удалить врача {emp.Fio}?", "Подтверждение",
                    MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
                return;

            try
            {
                using var conn = new NpgsqlConnection(ConnString);
                conn.Open();
                // На врача ссылается schedule и visitschedule, 
                // БД может выдать ошибку
                using var cmd = new NpgsqlCommand("DELETE FROM emp WHERE ID = @id", conn);
                cmd.Parameters.AddWithValue("@id", emp.Id);
                cmd.ExecuteNonQuery();

                _employees.Remove(emp);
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
