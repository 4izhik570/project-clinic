using Npgsql;

namespace MIS_Clinic.ModelsMVVM
{
    public class EmployeeService : IEmployeeService
    {
        private readonly string _connString =
            System.Configuration.ConfigurationManager.ConnectionStrings["MyConnection"].ConnectionString;

        public List<Employee> GetEmployees()
        {
            var list = new List<Employee>();
            using var conn = new NpgsqlConnection(_connString);
            conn.Open();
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
                list.Add(new Employee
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
            return list;
        }

        public List<ComboItem> GetSpecs()
        {
            var list = new List<ComboItem>();
            using var conn = new NpgsqlConnection(_connString);
            conn.Open();
            using var cmd = new NpgsqlCommand("SELECT ID, name FROM spec ORDER BY name", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(new ComboItem { Id = r.GetInt32(0), Name = r.GetString(1) });
            return list;
        }

        public List<ComboItem> GetCategories()
        {
            var list = new List<ComboItem>();
            using var conn = new NpgsqlConnection(_connString);
            conn.Open();
            using var cmd = new NpgsqlCommand("SELECT ID, name FROM category ORDER BY name", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(new ComboItem { Id = r.GetInt32(0), Name = r.GetString(1) });
            return list;
        }

        public List<ComboItem> GetSysUsers()
        {
            var list = new List<ComboItem>();
            using var conn = new NpgsqlConnection(_connString);
            conn.Open();
            using var cmd = new NpgsqlCommand("SELECT ID, login FROM sysuser ORDER BY login", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(new ComboItem { Id = r.GetInt32(0), Name = r.GetString(1) });
            return list;
        }

        public void SaveEmployee(Employee emp)
        {
            if (string.IsNullOrWhiteSpace(emp.Fio))
                throw new Exception("ФИО не может быть пустым.");

            using var conn = new NpgsqlConnection(_connString);
            conn.Open();

            if (emp.Id == 0)
            {
                using var cmd = new NpgsqlCommand(@"
                    INSERT INTO emp (cert_date, fio, areaID, categoryID, specID, sysuserID)
                            VALUES (@cert, @fio, @area, @cat, @spec, @sys)
                            RETURNING ID", conn);
                cmd.Parameters.AddWithValue("@cert", emp.CertDate ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@fio", emp.Fio);
                cmd.Parameters.AddWithValue("@area", emp.AreaId ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@cat", emp.CategoryId ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@spec", emp.SpecId ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@sys", emp.SysUserId ?? (object)DBNull.Value);
                emp.Id = (int)cmd.ExecuteScalar();
            }
            else
            {
                using var cmd = new NpgsqlCommand(@"
                    UPDATE emp 
                            SET cert_date = @cert, fio = @fio, areaID = @area, 
                                categoryID = @cat, specID = @spec, sysuserID = @sys
                            WHERE ID = @id", conn);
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

        public void DeleteEmployee(int id)
        {
            using var conn = new NpgsqlConnection(_connString);
            conn.Open();
            using var cmd = new NpgsqlCommand("DELETE FROM emp WHERE ID = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
    }
}