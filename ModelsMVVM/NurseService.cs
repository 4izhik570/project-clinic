using Npgsql;

namespace MIS_Clinic.ModelsMVVM
{
    public class NurseService : INurseService
    {
        private readonly string _connString =
            System.Configuration.ConfigurationManager.ConnectionStrings["MyConnection"].ConnectionString;

        public List<NursePatientItem> GetPatientsWithProcedures()
        {
            var list = new List<NursePatientItem>();
            using var conn = new NpgsqlConnection(_connString);
            conn.Open();
            using var cmd = new NpgsqlCommand(@"
                SELECT v.patientsnils, p.fio, v.ID
                FROM visitschedule v
                JOIN patient p ON p.snils = v.patientsnils
                WHERE EXISTS (
                    SELECT 1 FROM caseof c
                    WHERE c.visitscheduleID = v.ID AND c.quantity > 0
                )
                ORDER BY p.fio", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new NursePatientItem
                {
                    PatientSnils = r.GetString(0),
                    PatientFio = r.IsDBNull(1) ? "" : r.GetString(1),
                    VisitScheduleId = r.GetInt32(2)
                });
            }
            return list;
        }

        public List<NurseProcedureItem> GetProceduresForVisit(int visitScheduleId)
        {
            var list = new List<NurseProcedureItem>();
            using var conn = new NpgsqlConnection(_connString);
            conn.Open();
            using var cmd = new NpgsqlCommand(@"
                SELECT c.ID, c.visitscheduleID, c.typecaseID, t.name, c.quantity
                FROM caseof c
                JOIN typecase t ON t.ID = c.typecaseID
                WHERE c.visitscheduleID = @v AND c.quantity > 0
                ORDER BY t.name", conn);
            cmd.Parameters.AddWithValue("@v", visitScheduleId);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new NurseProcedureItem
                {
                    CaseofId = r.GetInt32(0),
                    VisitScheduleId = r.GetInt32(1),
                    TypeCaseId = r.GetInt32(2),
                    TypeCaseName = r.GetString(3),
                    Quantity = r.GetInt32(4)
                });
            }
            return list;
        }

        public void MarkProcedureDone(int caseofId, int? empId)
        {
            using var conn = new NpgsqlConnection(_connString);
            conn.Open();
            using var tx = conn.BeginTransaction();

            // 1. Узнаём текущее количество
            int quantity;
            using (var cmd = new NpgsqlCommand(
                "SELECT quantity FROM caseof WHERE ID = @id FOR UPDATE", conn, tx))
            {
                cmd.Parameters.AddWithValue("@id", caseofId);
                var res = cmd.ExecuteScalar();
                if (res == null)
                {
                    tx.Rollback();
                    throw new InvalidOperationException("Назначение не найдено.");
                }
                quantity = Convert.ToInt32(res);
                if (quantity <= 0)
                {
                    tx.Rollback();
                    throw new InvalidOperationException("Процедура уже выполнена (количество 0).");
                }
            }

            // 2. Фиксируем выполнение в proced
            using (var cmd = new NpgsqlCommand(@"
                INSERT INTO proced (pdate, caseofID, empID)
                VALUES (CURRENT_DATE, @c, @e)", conn, tx))
            {
                cmd.Parameters.AddWithValue("@c", caseofId);
                cmd.Parameters.AddWithValue("@e", empId.HasValue ? (object)empId.Value : DBNull.Value);
                cmd.ExecuteNonQuery();
            }

            // 3. Уменьшаем количество
            using (var cmd = new NpgsqlCommand(
                "UPDATE caseof SET quantity = quantity - 1 WHERE ID = @id", conn, tx))
            {
                cmd.Parameters.AddWithValue("@id", caseofId);
                cmd.ExecuteNonQuery();
            }

            tx.Commit();
        }
    }
}