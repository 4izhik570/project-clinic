namespace MIS_Clinic.ModelsMVVM
{
    public interface IAuthService
    {
        AuthResult Authentificate(string login, string password);
    }
}
public class UserSession
{
    public int UserId { get; set; }
    public string Login { get; set; }
    public string RoleName { get; set; }
    public string Fio { get; set; }
    public int? EmpId { get; set; } // Если это врач
}

// Модель результата аутентификации
public class AuthResult
{
    public bool Success { get; set; }
    public UserSession Session { get; set; }
    public string ErrorMessage { get; set; }

    public static AuthResult Ok(UserSession session) =>
        new AuthResult { Success = true, Session = session };

    public static AuthResult Fail(string message) =>
        new AuthResult { Success = false, ErrorMessage = message };
}