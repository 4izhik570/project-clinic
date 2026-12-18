using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MIS_Clinic.ModelsMVVM;

namespace MIS_Clinic.ViewModelsMVVM
{
    public partial class LoginWindowViewModel : ObservableObject
    {
        private readonly IAuthService _authService;

        [ObservableProperty]
        private string _login;

        [ObservableProperty]
        private string _password;

        // Событие успешного входа — View подпишется и откроет MainWindow
        public event Action<UserSession> LoginSuccessful;

        // Событие ошибки — View покажет MessageBox
        public event Action<string> LoginFailed;

        //public LoginWindowViewModel() : this(new AuthService()) { }

        public LoginWindowViewModel(IAuthService authService)
        {
            _authService = authService;
        }

        [RelayCommand]
        private void ExecuteLogin()
        {
            var result = _authService.Authentificate(Login, Password);

            if (result.Success)
                LoginSuccessful?.Invoke(result.Session);
            else
                LoginFailed?.Invoke(result.ErrorMessage);
        }
    }
}