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
            using var cmd = new NpgsqlCommand("SELECT snils, fio FROM patient ORDER BY fio", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new PatientItem
                {
                    Snils = r.GetString(0),
                    Fio = r.GetString(1)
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

        public List<PatientItem> GetPatientsForDoctor(int empId)
        {
            // Если врач — терапевт, фильтруем по участку. Иначе — все пациенты.
            bool therapist = IsTherapist(empId);
            int? doctorArea = GetDoctorArea(empId);

            var list = new List<PatientItem>();
            using var conn = new NpgsqlConnection(_connString);
            conn.Open();

            string sql = @"
                SELECT p.snils, p.fio
                FROM patient p
                LEFT JOIN street s ON s.ID = p.streetID
                WHERE 1=1";

            if (therapist)
            {
                if (doctorArea.HasValue)
                    sql += " AND s.areaID = @area";
                else
                    sql += " AND 1=0";   // у терапевта нет участка — никого не показываем
            }

            sql += " ORDER BY p.fio";

            using var cmd = new NpgsqlCommand(sql, conn);
            if (therapist && doctorArea.HasValue)
                cmd.Parameters.AddWithValue("@area", doctorArea.Value);

            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(new PatientItem
                {
                    Snils = r.GetString(0),
                    Fio = r.GetString(1)
                });
            return list;
        }
    }
}