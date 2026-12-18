using Microsoft.EntityFrameworkCore;
using MIS_Clinic.ModelsMVVM;
using MIS_Clinic.ViewModelsMVVM;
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
    public partial class LoginWindow : Window
    {
        private readonly LoginWindowViewModel _viewModel;

        public LoginWindow()
        {
            InitializeComponent();

            _viewModel = new LoginWindowViewModel(new AuthService());
            this.DataContext = _viewModel;

            _viewModel.LoginSuccessful += OnLoginSuccessful;
            _viewModel.LoginFailed += OnLoginFailed;
        }

        private void OnLoginSuccessful(UserSession session)
        {
            var mainWindow = new MainWindow(session);
            mainWindow.Show();
            this.Close();
        }

        private void OnLoginFailed(string message)
        {
            MessageBox.Show(message, "Ошибка входа",
                MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        private void TxtPassword_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (DataContext is LoginWindowViewModel vm)
                vm.Password = TxtPassword.Password;
        }
    }
}
