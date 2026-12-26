using Npgsql;
using System.Diagnostics;
using System.Text.RegularExpressions;

namespace MIS_Clinic.ModelsMVVM
{
    public class PatientService : IPatientService
    {
        private readonly string _connString =
            System.Configuration.ConfigurationManager.ConnectionStrings["MyConnection"].ConnectionString;


        public bool SnilsIsValid(string snils, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(snils))
            {
                errorMessage = "СНИЛС не может быть пустым.";
                return false;
            }

            // Проверяем строгий формат XXX-XXX-XXX YY
            if (!Regex.IsMatch(snils, @"^\d{3}-\d{3}-\d{3} \d{2}$"))
            {
                errorMessage = "Неверный формат СНИЛС. Ожидается: XXX-XXX-XXX YY";
                return false;
            }

            // Оставляем только 11 цифр
            string digits = snils.Replace("-", "").Replace(" ", "");
            string numberPart = digits.Substring(0, 9);
            int controlNumber = int.Parse(digits.Substring(9, 2));

            // СНИЛС меньше или равный 001-001-998 не проверяется по контрольному числу
            if (long.Parse(numberPart) <= 1001998)
                return true;

            int sum = 0;
            for (int i = 0; i < 9; i++)
            {
                int digit = numberPart[i] - '0';
                sum += digit * (9 - i);
            }

            int calculatedControl = sum % 101;
            if (calculatedControl == 100)
                calculatedControl = 0;

            if (calculatedControl != controlNumber)
            {
                errorMessage = $"Некорректное контрольное число СНИЛС.";
                Debug.WriteLine($"ожидалось {calculatedControl:D2}");
                return false;
            }

            return true;
        }
        public List<PatientItem> GetAllPatients()
        {
            var list = new List<PatientItem>();
            using var conn = new NpgsqlConnection(_connString);
            conn.Open();
            using var cmd = new NpgsqlCommand(@"
                SELECT p.snils, p.card_num, p.polis, p.fio, p.pol, p.birthdate,
                       p.workplace, p.house_num, p.flat_num, p.streetID,
                       s.name, s.areaID
                FROM patient p
                LEFT JOIN street s ON s.ID = p.streetID
                ORDER BY p.fio", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new PatientItem
                {
                    Snils = r.GetString(0),
                    CardNum = r.GetString(1),
                    Polis = r.GetInt64(2),
                    Fio = r.GetString(3),
                    Pol = r.GetString(4),
                    Birthdate = r.GetDateTime(5),
                    Workplace = r.GetString(6),
                    HouseNum = r.GetString(7),
                    FlatNum = r.GetString(8),
                    Streetid = r.GetInt32(9),
                    StreetName = r.GetString(10),
                    AreaId = r.GetInt32(11),
                });
            }
            return list;
        }
        public List<ComboItem> GetStreets()
        {
            var list = new List<ComboItem>();
            using var conn = new NpgsqlConnection(_connString);
            conn.Open();
            using var cmd = new NpgsqlCommand("SELECT ID, name FROM street ORDER BY name", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(new ComboItem { Id = r.GetInt32(0), Name = r.GetString(1) });
            return list;
        }

        public void AddPatient(PatientItem p)
        {
            using var conn = new NpgsqlConnection(_connString);
            conn.Open();
            using var cmd = new NpgsqlCommand(@"
                INSERT INTO patient (snils, card_num, polis, fio, pol, birthdate,
                                     workplace, house_num, flat_num, streetID)
                VALUES (@snils, @card, @polis, @fio, @pol, @birth,
                        @work, @house, @flat, @street)", conn);
            cmd.Parameters.AddWithValue("@snils", p.Snils);
            cmd.Parameters.AddWithValue("@card", p.CardNum ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@polis", p.Polis);
            cmd.Parameters.AddWithValue("@fio", p.Fio ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@pol", p.Pol ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@birth", p.Birthdate == DateTime.MinValue ? (object)DBNull.Value : p.Birthdate);
            cmd.Parameters.AddWithValue("@work", p.Workplace ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@house", p.HouseNum ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@flat", p.FlatNum ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@street", p.Streetid == 0 ? (object)DBNull.Value : p.Streetid);
            cmd.ExecuteNonQuery();
        }

        public void UpdatePatient(PatientItem p)
        {
            using var conn = new NpgsqlConnection(_connString);
            conn.Open();
            using var cmd = new NpgsqlCommand(@"
                UPDATE patient
                SET card_num = @card, polis = @polis, fio = @fio, pol = @pol,
                    birthdate = @birth, workplace = @work, house_num = @house,
                    flat_num = @flat, streetID = @street
                WHERE snils = @snils", conn);
            cmd.Parameters.AddWithValue("@card", p.CardNum ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@polis", p.Polis);
            cmd.Parameters.AddWithValue("@fio", p.Fio ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@pol", p.Pol ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@birth", p.Birthdate == DateTime.MinValue ? (object)DBNull.Value : p.Birthdate);
            cmd.Parameters.AddWithValue("@work", p.Workplace ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@house", p.HouseNum ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@flat", p.FlatNum ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@street", p.Streetid == 0 ? (object)DBNull.Value : p.Streetid);
            cmd.Parameters.AddWithValue("@snils", p.Snils);
            cmd.ExecuteNonQuery();
        }

        public void DeletePatient(string snils)
        {
            using var conn = new NpgsqlConnection(_connString);
            conn.Open();
            using var cmd = new NpgsqlCommand("DELETE FROM patient WHERE snils = @snils", conn);
            cmd.Parameters.AddWithValue("@snils", snils);
            cmd.ExecuteNonQuery();
        }

        public bool IsTherapist(int empId)
        {
            using var conn = new NpgsqlConnection(_connString);
            conn.Open();
            using var cmd = new NpgsqlCommand(@"
                SELECT 1
                FROM emp e
                JOIN spec s ON s.ID = e.specID
                WHERE e.ID = @e AND LOWER(s.name) = 'терапевт'", conn);
            cmd.Parameters.AddWithValue("@e", empId);
            return cmd.ExecuteScalar() != null;
        }

        public int? GetDoctorArea(int empId)
        {
            using var conn = new NpgsqlConnection(_connString);
            conn.Open();
            using var cmd = new NpgsqlCommand("SELECT areaID FROM emp WHERE ID = @e", conn);
            cmd.Parameters.AddWithValue("@e", empId);
            var res = cmd.ExecuteScalar();
            return res == null || res == DBNull.Value ? (int?)null : Convert.ToInt32(res);
        }

        public int? GetPatientArea(string snils)
        {
            using var conn = new NpgsqlConnection(_connString);
            conn.Open();
            using var cmd = new NpgsqlCommand(@"
                SELECT s.areaID
                FROM patient p
                LEFT JOIN street s ON s.ID = p.streetID
                WHERE p.snils = @s", conn);
            cmd.Parameters.AddWithValue("@s", snils);
            var res = cmd.ExecuteScalar();
            return res == null || res == DBNull.Value ? (int?)null : Convert.ToInt32(res);
        }
        public bool Exists(string snils)
        {
            if (string.IsNullOrWhiteSpace(snils)) return false;

            using var conn = new NpgsqlConnection(_connString);
            conn.Open();
            using var cmd = new NpgsqlCommand("SELECT 1 FROM patient WHERE snils = @s", conn);
            cmd.Parameters.AddWithValue("@s", snils);
            return cmd.ExecuteScalar() != null;
        }
    }
}