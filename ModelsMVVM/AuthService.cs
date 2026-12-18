using Npgsql;
namespace MIS_Clinic.ModelsMVVM
{
    public class AuthService : IAuthService
    {
        private readonly string _connString =
            System.Configuration.ConfigurationManager.ConnectionStrings["MyConnection"].ConnectionString;

        public AuthResult Authentificate(string login, string password)
        {
            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
                return AuthResult.Fail("Введите логин и пароль.");

            try
            {
                using var conn = new NpgsqlConnection(_connString);
                conn.Open();

                const string sql = @"
                    SELECT u.ID, u.login, r.name,
                           COALESCE(e.fio, op.fio, 'ФИО не указано') AS Fio,
                           e.ID AS EmpID
                    FROM sysuser u
                    JOIN sysrole r ON u.sysroleID = r.ID
                    LEFT JOIN emp e ON e.sysuserID = u.ID
                    LEFT JOIN sysoperator op ON op.sysuserID = u.ID
                    WHERE u.login = @login AND u.password_hash = @password";

                using var cmd = new NpgsqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@login", login);
                cmd.Parameters.AddWithValue("@password", password);

                using var reader = cmd.ExecuteReader();
                if (!reader.Read())
                    return AuthResult.Fail("Неверный логин или пароль!");

                var session = new UserSession
                {
                    UserId = reader.GetInt32(0),
                    Login = reader.GetString(1),
                    RoleName = reader.GetString(2),
                    Fio = reader.IsDBNull(3) ? "Неизвестно" : reader.GetString(3),
                    EmpId = reader.IsDBNull(4) ? (int?)null : reader.GetInt32(4)
                };

                return AuthResult.Ok(session);
            }
            catch (NpgsqlException ex)
            {
                return AuthResult.Fail($"Ошибка подключения к БД: {ex.Message}");
            }
        }
    }
}