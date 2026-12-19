using Npgsql;
using MIS_Clinic.ModelsMVVM;

namespace MIS_Clinic.ModelsMVVM
{
    public class DictionaryService : IDictionaryService
    {
        private readonly string _connString =
            System.Configuration.ConfigurationManager.ConnectionStrings["MyConnection"].ConnectionString;

        public List<SpecRow> GetSpecs()
        {
            var list = new List<SpecRow>();
            using var conn = new NpgsqlConnection(_connString);
            conn.Open();
            using var cmd = new NpgsqlCommand("SELECT ID, name, vtime FROM spec ORDER BY ID", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new SpecRow
                {
                    Id = r.GetInt32(0),
                    Name = r.IsDBNull(1) ? null : r.GetString(1),
                    VMinutes = r.IsDBNull(2) ? (int?)null : (int)r.GetTimeSpan(2).TotalMinutes
                });
            }
            return list;
        }

        public List<NameRow> GetSimple(string table)
        {
            var list = new List<NameRow>();
            using var conn = new NpgsqlConnection(_connString);
            conn.Open();
            using var cmd = new NpgsqlCommand($"SELECT ID, name FROM {table} ORDER BY ID", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(new NameRow
                {
                    Id = r.GetInt32(0),
                    Name = r.IsDBNull(1) ? null : r.GetString(1)
                });
            return list;
        }

        public List<StreetRow> GetStreets()
        {
            var list = new List<StreetRow>();
            using var conn = new NpgsqlConnection(_connString);
            conn.Open();
            using var cmd = new NpgsqlCommand("SELECT ID, name, areaID FROM street ORDER BY ID", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(new StreetRow
                {
                    Id = r.GetInt32(0),
                    Name = r.IsDBNull(1) ? null : r.GetString(1),
                    AreaId = r.IsDBNull(2) ? (int?)null : r.GetInt32(2)
                });
            return list;
        }

        public List<MainDiagRow> GetMainDiags()
        {
            var list = new List<MainDiagRow>();
            using var conn = new NpgsqlConnection(_connString);
            conn.Open();
            using var cmd = new NpgsqlCommand("SELECT ID, name FROM maindiag ORDER BY ID", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(new MainDiagRow
                {
                    Id = r.GetString(0),
                    Name = r.IsDBNull(1) ? null : r.GetString(1)
                });
            return list;
        }

        // ViewModel передаёт три списка: новые, изменённые, удалённые.
        // Сервис только выполняет SQL, никакой логики сравнения.

        public void SaveSpecs(List<SpecRow> inserted, List<SpecRow> updated, List<SpecRow> deleted)
        {
            using var conn = new NpgsqlConnection(_connString);
            conn.Open();
            using var tx = conn.BeginTransaction();

            foreach (var d in deleted)
            {
                using var cmd = new NpgsqlCommand("DELETE FROM spec WHERE ID = @id", conn, tx);
                cmd.Parameters.AddWithValue("@id", d.Id);
                cmd.ExecuteNonQuery();
            }
            foreach (var u in updated)
            {
                var tfm = u.VMinutes.HasValue ? TimeSpan.FromMinutes(u.VMinutes.Value) : (TimeSpan?)null;
                using var cmd = new NpgsqlCommand("UPDATE spec SET name = @n, vtime = @v WHERE ID = @id", conn, tx);

                cmd.Parameters.AddWithValue("@n", u.Name ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@v", tfm ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@id", u.Id);
                cmd.ExecuteNonQuery();
            }
            foreach (var i in inserted)
            {
                var tfm = i.VMinutes.HasValue ? TimeSpan.FromMinutes(i.VMinutes.Value) : (TimeSpan?)null;
                using var cmd = new NpgsqlCommand(
                    "INSERT INTO spec (name, vtime) VALUES (@n, @v) RETURNING ID", conn, tx);
                cmd.Parameters.AddWithValue("@n", i.Name ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@v", tfm ?? (object)DBNull.Value);
                i.Id = (int)cmd.ExecuteScalar();
            }
            tx.Commit();
        }

        public void SaveSimple(string table, List<NameRow> inserted, List<NameRow> updated, List<NameRow> deleted)
        {
            using var conn = new NpgsqlConnection(_connString);
            conn.Open();
            using var tx = conn.BeginTransaction();

            foreach (var d in deleted)
            {
                using var cmd = new NpgsqlCommand($"DELETE FROM {table} WHERE ID = @id", conn, tx);
                cmd.Parameters.AddWithValue("@id", d.Id);
                cmd.ExecuteNonQuery();
            }
            foreach (var u in updated)
            {
                using var cmd = new NpgsqlCommand($"UPDATE {table} SET name = @n WHERE ID = @id", conn, tx);
                cmd.Parameters.AddWithValue("@n", u.Name ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@id", u.Id);
                cmd.ExecuteNonQuery();
            }
            foreach (var i in inserted)
            {
                using var cmd = new NpgsqlCommand($"INSERT INTO {table} (name) VALUES (@n) RETURNING ID", conn, tx);
                cmd.Parameters.AddWithValue("@n", i.Name ?? (object)DBNull.Value);
                i.Id = (int)cmd.ExecuteScalar();
            }
            tx.Commit();
        }

        public void SaveStreets(List<StreetRow> inserted, List<StreetRow> updated, List<StreetRow> deleted)
        {
            using var conn = new NpgsqlConnection(_connString);
            conn.Open();
            using var tx = conn.BeginTransaction();

            foreach (var d in deleted)
            {
                using var cmd = new NpgsqlCommand("DELETE FROM street WHERE ID = @id", conn, tx);
                cmd.Parameters.AddWithValue("@id", d.Id);
                cmd.ExecuteNonQuery();
            }
            foreach (var u in updated)
            {
                using var cmd = new NpgsqlCommand("UPDATE street SET name = @n, areaID = @a WHERE ID = @id", conn, tx);
                cmd.Parameters.AddWithValue("@n", u.Name ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@a", u.AreaId ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@id", u.Id);
                cmd.ExecuteNonQuery();
            }
            foreach (var i in inserted)
            {
                using var cmd = new NpgsqlCommand(
                    "INSERT INTO street (name, areaID) VALUES (@n, @a) RETURNING ID", conn, tx);
                cmd.Parameters.AddWithValue("@n", i.Name ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@a", i.AreaId ?? (object)DBNull.Value);
                i.Id = (int)cmd.ExecuteScalar();
            }
            tx.Commit();
        }

        public void SaveMainDiags(List<MainDiagRow> inserted, List<MainDiagRow> updated, List<MainDiagRow> deleted)
        {
            using var conn = new NpgsqlConnection(_connString);
            conn.Open();
            using var tx = conn.BeginTransaction();

            foreach (var d in deleted)
            {
                using var cmd = new NpgsqlCommand("DELETE FROM maindiag WHERE ID = @id", conn, tx);
                cmd.Parameters.AddWithValue("@id", d.Id);
                cmd.ExecuteNonQuery();
            }
            foreach (var u in updated)
            {
                using var cmd = new NpgsqlCommand("UPDATE maindiag SET name = @n WHERE ID = @id", conn, tx);
                cmd.Parameters.AddWithValue("@n", u.Name ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@id", u.Id);
                cmd.ExecuteNonQuery();
            }
            foreach (var i in inserted)
            {
                using var cmd = new NpgsqlCommand("INSERT INTO maindiag (ID, name) VALUES (@id, @n)", conn, tx);
                cmd.Parameters.AddWithValue("@id", i.Id);
                cmd.Parameters.AddWithValue("@n", i.Name ?? (object)DBNull.Value);
                cmd.ExecuteNonQuery();
            }
            tx.Commit();
        }
    }
}