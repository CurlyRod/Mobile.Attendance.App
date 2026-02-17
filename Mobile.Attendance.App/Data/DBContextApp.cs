using SQLite;

namespace MobileApp.Attendance.Data
{
    public class DBContextApp
    {
        private readonly SQLiteAsyncConnection _connection;

        public DBContextApp(string dbPath)
        {
            _connection = new SQLiteAsyncConnection(dbPath);
        }

        public SQLiteAsyncConnection GetConnection() => _connection;
    }
}
