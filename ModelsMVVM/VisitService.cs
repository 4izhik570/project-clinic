using Npgsql;
using System.Windows.Documents;
namespace MIS_Clinic.ModelsMVVM
{

    public class VisitService : IVisitService
    {
        private readonly string _connString =
            System.Configuration.ConfigurationManager.ConnectionStrings["MyConnection"].ConnectionString;

        public List<VisitItem> GetVisitsForDate(int empId, DateTime date)
        {
            var list = new List<VisitItem>();
            using var conn = new NpgsqlConnection(_connString);
            conn.Open();

            // visitschedule за дату: vfrom в пределах [date, date+1)
            using var cmd = new NpgsqlCommand(@"
            SELECT v.ID, v.vfrom, v.vto, v.patientsnils, p.fio,
                   v.maindiagID, m.name
            FROM visitschedule v
            LEFT JOIN patient p ON p.snils = v.patientsnils
            LEFT JOIN maindiag m ON m.ID = v.maindiagID
            WHERE v.empID = @e
              AND v.vfrom >= @d AND v.vfrom < @d2
            ORDER BY v.vfrom", conn);
            cmd.Parameters.AddWithValue("@e", empId);
            cmd.Parameters.AddWithValue("@d", date.Date);
            cmd.Parameters.AddWithValue("@d2", date.Date.AddDays(1));

            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new VisitItem
                {
                    VisitScheduleId = r.GetInt32(0),
                    VFrom = r.GetDateTime(1),
                    VTo = r.GetDateTime(2),
                    PatientSnils = r.IsDBNull(3) ? null : r.GetString(3),
                    PatientFio = r.IsDBNull(4) ? null : r.GetString(4),
                    MainDiagId = r.IsDBNull(5) ? null : r.GetString(5),
                    MainDiagName = r.IsDBNull(6) ? null : r.GetString(6)
                });
            }
            return list;
        }

        public bool SaveDiagnosis(int visitScheduleId, string maindiagId)
        {
            using var conn = new NpgsqlConnection(_connString);
            conn.Open();
            using var cmd = new NpgsqlCommand(@"
            UPDATE visitschedule
            SET maindiagID = @m
            WHERE ID = @id", conn);
            cmd.Parameters.AddWithValue("@m", string.IsNullOrEmpty(maindiagId)
                ? (object)DBNull.Value
                : maindiagId);
            cmd.Parameters.AddWithValue("@id", visitScheduleId);
            return cmd.ExecuteNonQuery() > 0;
        }
        public List<MainDiagItem> GetDiagnoses()
        {
            var list = new List<MainDiagItem>();
            using var conn = new NpgsqlConnection(_connString);
            conn.Open();
            using var cmd = new NpgsqlCommand("SELECT ID, name FROM maindiag ORDER BY name", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(new MainDiagItem { Id = r.GetString(0), Name = r.GetString(1) });
            return list;
        }
    }
}