using Mobile.Attendance.App.Data.Tables;
using SQLite;

namespace Mobile.Attendance.App.Services
{
    public class StudentService
    {
        private readonly DatabaseService _databaseService;
        private SQLiteAsyncConnection _db;

        public StudentService(DatabaseService databaseService)
        {
            _databaseService = databaseService;
        }

        /// <summary>
        /// Ensures the SQLite connection is created once.
        /// </summary>
        private async Task EnsureInitializedAsync()
        {
            if (_db != null)
                return;

            _db = await _databaseService.GetConnectionAsync();
        }
        public async Task AddStudentAsync(Student student)
        {
            await EnsureInitializedAsync();
            await _db.InsertAsync(student);
        }


        public async Task<List<Student>> GetAllStudentsAsync()
        {
              await EnsureInitializedAsync();
            return await _db.QueryAsync<Student>(
                "SELECT * FROM user_table"
            );
        }
    }
}
