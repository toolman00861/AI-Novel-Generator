using System;
using System.Collections.Generic;
using System.Data.SQLite;

namespace Ai_Novel_Generator.Repository
{
    using Ai_Novel_Generator.Model;
    using System;
    using System.Collections.Generic;
    using System.Data.SQLite;

    public class ChapterRepository
    {
        private readonly string _connectionString;

        public ChapterRepository(string dbPath)
        {
            _connectionString = $"Data Source={dbPath}";
            Init();
        }

        // 初始化数据库并创建表
        private void Init()
        {
            using var conn = new SQLiteConnection(_connectionString);
            conn.Open();
            string sql = @"
        CREATE TABLE IF NOT EXISTS Chapters (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            ChapterIndex INTEGER NOT NULL,
            Title TEXT NOT NULL,
            Content TEXT NOT NULL,
            Summary TEXT
        );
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

        // 添加章节
        public void AddChapter(Chapter chapter)
        {
            using var conn = new SQLiteConnection(_connectionString);
            conn.Open();
            var sql = "INSERT INTO Chapters (ChapterIndex, Title, Content, Summary) VALUES (@i, @t, @c, @s)";
            using var cmd = new SQLiteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@i", chapter.ChapterIndex);
            cmd.Parameters.AddWithValue("@t", chapter.Title);
            cmd.Parameters.AddWithValue("@c", chapter.Content);
            cmd.Parameters.AddWithValue("@s", chapter.Summary);
            cmd.ExecuteNonQuery();
        }

        // 获取所有章节
        public List<Chapter> GetAllChapters()
        {
            var chapters = new List<Chapter>();
            using var conn = new SQLiteConnection(_connectionString);
            conn.Open();
            var sql = "SELECT Id, ChapterIndex, Title, Content, Summary FROM Chapters ORDER BY ChapterIndex";
            using var cmd = new SQLiteCommand(sql, conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                chapters.Add(new Chapter
                {
                    Id = reader.GetInt32(0),
                    ChapterIndex = reader.GetInt32(1),
                    Title = reader.GetString(2),
                    Content = reader.GetString(3),
                    Summary = reader.IsDBNull(4) ? "" : reader.GetString(4)
                });
            }
            return chapters;
        }

        // 获取某一章节
        public Chapter GetChapterById(int id)
        {
            using var conn = new SQLiteConnection(_connectionString);
            conn.Open();
            var sql = "SELECT Id, ChapterIndex, Title, Content, Summary FROM Chapters WHERE Id = @id";
            using var cmd = new SQLiteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new Chapter
                {
                    Id = reader.GetInt32(0),
                    ChapterIndex = reader.GetInt32(1),
                    Title = reader.GetString(2),
                    Content = reader.GetString(3),
                    Summary = reader.IsDBNull(4) ? "" : reader.GetString(4)
                };
            }
            return null;
        }

        // 更新章节
        public void UpdateChapter(Chapter chapter)
        {
            using var conn = new SQLiteConnection(_connectionString);
            conn.Open();
            var sql = "UPDATE Chapters SET Title = @t, Content = @c, Summary = @s WHERE Id = @id";
            using var cmd = new SQLiteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@t", chapter.Title);
            cmd.Parameters.AddWithValue("@c", chapter.Content);
            cmd.Parameters.AddWithValue("@s", chapter.Summary);
            cmd.Parameters.AddWithValue("@id", chapter.Id);
            cmd.ExecuteNonQuery();
        }

        // 删除章节
        public void DeleteChapter(int id)
        {
            using var conn = new SQLiteConnection(_connectionString);
            conn.Open();
            var sql = "DELETE FROM Chapters WHERE Id = @id";
            using var cmd = new SQLiteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
    }

}
