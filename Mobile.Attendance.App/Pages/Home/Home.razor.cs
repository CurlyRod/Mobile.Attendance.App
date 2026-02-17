using Microsoft.AspNetCore.Components;
using Mobile.Attendance.App.Services;
using Mobile.Attendance.App.Data.Tables;
using SQLite;

namespace Mobile.Attendance.App.Pages.Home
{
    public partial class Home
    {
        [Inject] private StudentService _studentService { get; set; }
        private SQLiteAsyncConnection _db;

        private bool IsLoading { get; set; } = true;
        private string studentId;
        private string name;
        private List<Student> students = new();
        protected override async Task OnInitializedAsync()
        {
            //var student = new Model
            //{
            //    student_id = "12345",
            //    first_name = "John",
            //    middle_name = "Doe",
            //    last_name = "Smith"
            //};

            //await _studentService.AddStudentAsync(student);
            students = await _studentService.GetAllStudentsAsync();

            await Task.Delay(1000);
            IsLoading = false;
        }

    }
}