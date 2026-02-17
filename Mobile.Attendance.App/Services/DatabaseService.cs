using SQLite;
using System;
using System.IO;
using System.Threading.Tasks;
using Mobile.Attendance.App.Data.Tables;

namespace Mobile.Attendance.App.Services
{
    public class DatabaseService
    {
        private readonly string _dbPath;
        private SQLiteAsyncConnection _connection;

        public DatabaseService()
        {
            // The final DB will always be in writable folder
            _dbPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "class-attendance.db"
            );
        }

        public async Task<SQLiteAsyncConnection> GetConnectionAsync()
        {
            if (_connection != null)
                return _connection;

            // 1️⃣ Copy template DB from Data folder if it doesn't exist
            if (!File.Exists(_dbPath))
            {
                // Data folder path at runtime depends on platform
                string templateDb = Path.Combine(FileSystem.AppDataDirectory, "Data/class-attendance.db");

                if (File.Exists(templateDb))
                {
                    File.Copy(templateDb, _dbPath);
                }
                else
                {
                    // If template does not exist, SQLite will create empty DB
                    System.Diagnostics.Debug.WriteLine("Template DB not found, creating empty DB.");
                }
            }

            _connection = new SQLiteAsyncConnection(_dbPath);

            // this will create tables if they don't exist, but won't overwrite existing data - rod
            await _connection.CreateTableAsync<Student>();
            await _connection.CreateTableAsync<Teacher>();
            await _connection.CreateTableAsync<SubjectDetails>();


            return _connection;
        }
    }
}
