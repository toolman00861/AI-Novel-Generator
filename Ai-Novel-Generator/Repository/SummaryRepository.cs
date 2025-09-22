using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SQLite;

namespace Ai_Novel_Generator.Repository
{
    public class SummaryRepository
    {
        private readonly string _connectionString;

        public SummaryRepository(string dbPath)
        {
            _connectionString = $"Data Source={dbPath}";
            Init(); // ✅ 初始化建表
        }

        private void Init()
        {
            using var conn = new SQLiteConnection(_connectionString);
            conn.Open();
            string sql = @"
                CREATE TABLE IF NOT EXISTS NovelSummary (
                    Id INTEGER PRIMARY KEY CHECK (Id = 1),
                    Content TEXT
                );
                CREATE TABLE IF NOT EXISTS CharacterSummary (
                    Id INTEGER PRIMARY KEY CHECK (Id = 1),
                    Content TEXT
                );";
            using var cmd = new SQLiteCommand(sql, conn);
            cmd.ExecuteNonQuery();
        }

        public void SaveNovelSummary(string text)
        {
            using var conn = new SQLiteConnection(_connectionString);
            conn.Open();
            var sql = "INSERT OR REPLACE INTO NovelSummary (Id, Content) VALUES (1, @c)";
            using var cmd = new SQLiteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@c", text);
            cmd.ExecuteNonQuery();
        }

        public string GetNovelSummary()
        {
            using var conn = new SQLiteConnection(_connectionString);
            conn.Open();
            var sql = "SELECT Content FROM NovelSummary WHERE Id = 1";
            using var cmd = new SQLiteCommand(sql, conn);
            var result = cmd.ExecuteScalar();
            return result?.ToString() ?? "";
        }

        public void SaveCharacterSummary(string text)
        {
            using var conn = new SQLiteConnection(_connectionString);
            conn.Open();
            var sql = "INSERT OR REPLACE INTO CharacterSummary (Id, Content) VALUES (1, @c)";
            using var cmd = new SQLiteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@c", text);
            cmd.ExecuteNonQuery();
        }

        public string GetCharacterSummary()
        {
            using var conn = new SQLiteConnection(_connectionString);
            conn.Open();
            var sql = "SELECT Content FROM CharacterSummary WHERE Id = 1";
            using var cmd = new SQLiteCommand(sql, conn);
            var result = cmd.ExecuteScalar();
            return result?.ToString() ?? "";
        }
    }
}
