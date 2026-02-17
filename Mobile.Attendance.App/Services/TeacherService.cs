using Mobile.Attendance.App.Data.Tables;
using Mobile.Attendance.App.Pages.Teacher.Subject;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mobile.Attendance.App.Services
{
    public  class TeacherService
    {
        private readonly DatabaseService _databaseService;
        private SQLiteAsyncConnection _db;

        public TeacherService(DatabaseService databaseService)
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
        public async Task AddSubject(SubjectDetails subjectDetails)
        {
            await EnsureInitializedAsync();
            await _db.InsertAsync(subjectDetails);
        }

        public async Task<List<SubjectDetails>> GetAllSubjectsAsync()
        {
            await EnsureInitializedAsync();
            return await _db.QueryAsync<SubjectDetails>(
                "SELECT * FROM subjects_table"
            );
        }

    }
}
