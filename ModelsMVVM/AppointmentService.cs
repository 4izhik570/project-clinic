using MIS_Clinic.ModelsMVVM;
using Npgsql;

namespace MIS_Clinic.ModelsMVVM
{
    public class AppointmentService : IAppointmentService
    {
        private readonly string _connString =
            System.Configuration.ConfigurationManager.ConnectionStrings["MyConnection"].ConnectionString;
        public List<ComboItem> GetEmployees()
        {
            var list = new List<ComboItem>();
            using var conn = new NpgsqlConnection(_connString);
            conn.Open();
            using var cmd = new NpgsqlCommand("SELECT ID, fio FROM emp ORDER BY fio", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(new ComboItem { Id = r.GetInt32(0), Name = r.GetString(1) });
            return list;
        }
        public List<SlotItem> GetSlotsForWeek(int empId, DateTime weekStart, DateTime weekEnd)
        {
            var list = new List<SlotItem>();
            using var conn = new NpgsqlConnection(_connString);
            conn.Open();
            using var cmd = new NpgsqlCommand(@"
                SELECT v.ID, v.vfrom, v.vto, v.patientsnils, p.fio
                FROM visitschedule v
                LEFT JOIN patient p ON p.snils = v.patientsnils
                WHERE v.empID = @e
                  AND v.vfrom >= @from AND v.vfrom < @to
                ORDER BY v.vfrom", conn);
            cmd.Parameters.AddWithValue("@e", empId);
            cmd.Parameters.AddWithValue("@from", weekStart);
            cmd.Parameters.AddWithValue("@to", weekEnd);

            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new SlotItem
                {
                    VisitScheduleId = r.GetInt32(0),
                    VFrom = r.GetDateTime(1),
                    VTo = r.GetDateTime(2),
                    PatientSnils = r.IsDBNull(3) ? null : r.GetString(3),
                    PatientFio = r.IsDBNull(4) ? null : r.GetString(4)
                });
            }
            return list;
        }

        public bool IsSlotFree(int visitScheduleId)
        {
            using var conn = new NpgsqlConnection(_connString);
            conn.Open();
            using var cmd = new NpgsqlCommand(
                "SELECT patientsnils FROM visitschedule WHERE ID = @id", conn);
            cmd.Parameters.AddWithValue("@id", visitScheduleId);
            var result = cmd.ExecuteScalar();
            return result == null || result == DBNull.Value;
        }

        public void BookSlot(int visitScheduleId, string snils)
        {
            using var conn = new NpgsqlConnection(_connString);
            conn.Open();
            using var cmd = new NpgsqlCommand(@"
                UPDATE visitschedule
                SET patientsnils = @s
                WHERE ID = @id AND patientsnils IS NULL", conn);
            cmd.Parameters.AddWithValue("@s", snils);
            cmd.Parameters.AddWithValue("@id", visitScheduleId);
            int affected = cmd.ExecuteNonQuery();
            if (affected == 0)
                throw new InvalidOperationException("Слот уже занят.");
        }

        public void CancelAppointment(int visitScheduleId)
        {
            using var conn = new NpgsqlConnection(_connString);
            conn.Open();
            using var cmd = new NpgsqlCommand(@"
                UPDATE visitschedule
                SET patientsnils = NULL, maindiagID = NULL
                WHERE ID = @id", conn);
            cmd.Parameters.AddWithValue("@id", visitScheduleId);
            cmd.ExecuteNonQuery();
        }

        public string GetPatientFio(string snils)
        {
            using var conn = new NpgsqlConnection(_connString);
            conn.Open();
            using var cmd = new NpgsqlCommand("SELECT fio FROM patient WHERE snils = @s", conn);
            cmd.Parameters.AddWithValue("@s", snils);
            using var r = cmd.ExecuteReader();
            return r.Read() ? (r.IsDBNull(0) ? null : r.GetString(0)) : null;
        }
    }
}
