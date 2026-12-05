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
    /// Логика взаимодействия для LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string login = TxtLogin.Text;
            string password = TxtPassword.Password; // Используйте PasswordBox

            string connString = System.Configuration.ConfigurationManager.ConnectionStrings["MyConnection"].ConnectionString;

            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();
                // Запрос с учетом схемы
                string sql = @"SELECT u.ID, u.login, r.name, COALESCE(e.fio, op.fio, 'ФИО не указано') AS Fio, e.ID AS EmpID
                                FROM sysuser u
                                JOIN sysrole r ON u.sysroleID = r.ID
                                LEFT JOIN emp e ON e.sysuserID = u.ID
                                LEFT JOIN sysoperator op ON op.sysuserID = u.ID
                                WHERE u.login = @login AND u.password_hash = @password";

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@login", login);
                    cmd.Parameters.AddWithValue("@password", password);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            var session = new UserSession
                            {
                                UserId = reader.GetInt32(0),
                                Login = reader.GetString(1),
                                RoleName = reader.GetString(2), // Предполагаем, что роль хранится как строка
                                Fio = reader.IsDBNull(3) ? "Неизвестно" : reader.GetString(3),
                                EmpId = reader.IsDBNull(4) ? (int?)null : reader.GetInt32(4)
                            };

                            // Открываем главное окно
                            var mainWindow = new MainWindow(session);
                            mainWindow.Show();
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("Неверный логин или пароль!");
                        }
                    }
                }
            }
        }
    }
}
