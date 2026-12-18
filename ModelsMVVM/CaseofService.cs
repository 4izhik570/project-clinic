using Npgsql;

namespace MIS_Clinic.ModelsMVVM
{
    public class CaseofService : ICaseofService
    {
        private readonly string _connString = System.Configuration.ConfigurationManager.ConnectionStrings["MyConnection"].ConnectionString;

        public List<CaseofItem> GetCaseofByVisit(int visitScheduleId)
        {
            var list = new List<CaseofItem>();
            using var conn = new NpgsqlConnection(_connString);
            conn.Open();

            using var cmd = new NpgsqlCommand(@"
            SELECT c.ID, c.quantity, c.typecaseID, t.name, c.visitscheduleID
            FROM caseof c
            JOIN typecase t ON t.ID = c.typecaseID
            WHERE c.visitscheduleID = @v
            ORDER BY c.ID", conn);
            cmd.Parameters.AddWithValue("@v", visitScheduleId);

            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new CaseofItem
                {
                    Id = r.GetInt32(0),
                    Quantity = r.GetInt32(1),
                    TypeCaseId = r.GetInt32(2),
                    TypeCaseName = r.GetString(3),
                    VisitScheduleId = r.GetInt32(4)
                });
            }
            return list;
        }

        public List<TypeCaseItem> GetTypeCases()
        {
            var list = new List<TypeCaseItem>();
            using var conn = new NpgsqlConnection(_connString);
            conn.Open();

            using var cmd = new NpgsqlCommand("SELECT ID, name FROM typecase ORDER BY name", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(new TypeCaseItem { Id = r.GetInt32(0), Name = r.GetString(1) });

            return list;
        }

        public int AddCaseof(int visitScheduleId, int typeCaseId, int quantity)
        {
            using var conn = new NpgsqlConnection(_connString);
            conn.Open();

            using var cmd = new NpgsqlCommand(@"
            INSERT INTO caseof (quantity, typecaseID, visitscheduleID)
            VALUES (@q, @t, @v)
            RETURNING ID", conn);
            cmd.Parameters.AddWithValue("@q", quantity);
            cmd.Parameters.AddWithValue("@t", typeCaseId);
            cmd.Parameters.AddWithValue("@v", visitScheduleId);

            return (int)cmd.ExecuteScalar();
        }

        public bool UpdateCaseof(int caseofId, int typeCaseId, int quantity)
        {
            using var conn = new NpgsqlConnection(_connString);
            conn.Open();

            using var cmd = new NpgsqlCommand(@"
            UPDATE caseof
            SET typecaseID = @t, quantity = @q
            WHERE ID = @id", conn);
            cmd.Parameters.AddWithValue("@t", typeCaseId);
            cmd.Parameters.AddWithValue("@q", quantity);
            cmd.Parameters.AddWithValue("@id", caseofId);

            return cmd.ExecuteNonQuery() > 0;
        }

        public bool DeleteCaseof(int caseofId)
        {
            using var conn = new NpgsqlConnection(_connString);
            conn.Open();

            using var cmd = new NpgsqlCommand("DELETE FROM caseof WHERE ID = @id", conn);
            cmd.Parameters.AddWithValue("@id", caseofId);

            return cmd.ExecuteNonQuery() > 0;
        }
    }
}
