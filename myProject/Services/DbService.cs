using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace myProject.Services
{

    public static class DbConn
    {
        public static string ConnectionString = "";
    }

    public class DbService
    {
        private readonly string _connectionString;

        public DbService(string connectionString)
        {
            _connectionString = connectionString;
        }

        public void Execute(string sql, Dictionary<string, object> parameters = null)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            using var cmd = conn.CreateCommand();
            cmd.CommandText = sql;

            if (parameters != null)
            {
                foreach (var kv in parameters)
                    cmd.Parameters.AddWithValue("@" + kv.Key, kv.Value ?? DBNull.Value);
            }

            cmd.ExecuteNonQuery();
        }

        public List<T> Select<T>(string sql, Dictionary<string, object> parameters = null)
        {
            var list = new List<T>();

            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            using var cmd = conn.CreateCommand();
            cmd.CommandText = sql;

            if (parameters != null)
            {
                foreach (var kv in parameters)
                    cmd.Parameters.AddWithValue("@" + kv.Key, kv.Value ?? DBNull.Value);
            }

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                var dict = new Dictionary<string, object>();
                for (int i = 0; i < reader.FieldCount; i++)
                    dict[reader.GetName(i)] = reader.GetValue(i);

                string json = JsonSerializer.Serialize(dict);
                list.Add(JsonSerializer.Deserialize<T>(json));
            }

            return list;
        }
    }
}
