using Npgsql;

namespace MIS_Clinic.ModelsMVVM
{
    public class PatientService : IPatientService
    {
        private readonly string _connString =
            System.Configuration.ConfigurationManager.ConnectionStrings["MyConnection"].ConnectionString;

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
    }
}