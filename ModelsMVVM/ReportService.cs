using Npgsql;

namespace MIS_Clinic.ModelsMVVM
{
    public class ReportService : IReportService
    {
        private readonly string _connString =
            System.Configuration.ConfigurationManager.ConnectionStrings["MyConnection"].ConnectionString;

        public List<ReportRow> GetMorbidityByMonth(int year, int month)
        {
            var start = new DateTime(year, month, 1);
            var end = start.AddMonths(1);

            var list = new List<ReportRow>();
            using var conn = new NpgsqlConnection(_connString);
            conn.Open();

            using var cmd = new NpgsqlCommand(@"
                SELECT m.ID, m.name, COUNT(*) AS cnt
                FROM visitschedule v
                JOIN maindiag m ON m.ID = v.maindiagID
                WHERE v.maindiagID IS NOT NULL
                  AND v.vfrom >= @from AND v.vfrom < @to
                GROUP BY m.ID, m.name
                ORDER BY cnt DESC, m.name", conn);
            cmd.Parameters.AddWithValue("@from", start);
            cmd.Parameters.AddWithValue("@to", end);

            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new ReportRow
                {
                    DiagId = r.GetString(0),
                    DiagName = r.IsDBNull(1) ? "" : r.GetString(1),
                    Count = r.GetInt32(2)
                });
            }
            return list;
        }
    }
}