using System;
using System.Data.SQLite;
using System.IO;
using System.Windows;

namespace TimeTrackerApp
{
    public static class DatabaseHelper
    {
        private static readonly string DatabasePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            "TimeTracker.db");

        private static SQLiteConnection GetConnection()
        {
            var connection = new SQLiteConnection($"Data Source={DatabasePath};Version=3;");
            connection.Open();
            return connection;
        }

        public static void InitializeDatabase()
        {
            if (!File.Exists(DatabasePath))
            {
                using (var connection = GetConnection())
                {
                    var command = new SQLiteCommand(
                        "CREATE TABLE IF NOT EXISTS Activities (" +
                        "Id INTEGER PRIMARY KEY AUTOINCREMENT, " +
                        "Timestamp TEXT NOT NULL, " +
                        "IntervalMinutes INTEGER NOT NULL, " +
                        "Activity TEXT NOT NULL)", connection);
                    command.ExecuteNonQuery();
                }
            }
        }

        public static void SaveRecord(int intervalMinutes, string activity)
        {
            try
            {
                using (var connection = GetConnection())
                {
                    var command = new SQLiteCommand(
                        "INSERT INTO Activities (Timestamp, IntervalMinutes, Activity) " +
                        "VALUES (@timestamp, @interval, @activity)", connection);
                    
                    command.Parameters.AddWithValue("@timestamp", DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
                    command.Parameters.AddWithValue("@interval", intervalMinutes);
                    command.Parameters.AddWithValue("@activity", activity);
                    
                    command.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"保存记录失败: {ex.Message}", "错误", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public static string GetAllRecords()
        {
            try
            {
                using (var connection = GetConnection())
                {
                    var command = new SQLiteCommand(
                        "SELECT Timestamp, IntervalMinutes, Activity FROM Activities " +
                        "ORDER BY Timestamp DESC", connection);
                    
                    using (var reader = command.ExecuteReader())
                    {
                        var result = new System.Text.StringBuilder();
                        while (reader.Read())
                        {
                            result.AppendLine($"{reader["Timestamp"]} - 过去{reader["IntervalMinutes"]}分钟: {reader["Activity"]}");
                        }
                        return result.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"读取记录失败: {ex.Message}", "错误");
                return string.Empty;
            }
        }
    }
}