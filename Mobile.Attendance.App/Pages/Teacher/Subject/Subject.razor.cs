using Microsoft.AspNetCore.Components;
using Mobile.Attendance.App.Data.Tables;
using Mobile.Attendance.App.Services;


namespace Mobile.Attendance.App.Pages.Teacher.Subject
{
    public partial class Subject
    {
        [Inject] private TeacherService _teacherService { get; set; } 
        public bool IsLoading { get; set; } = true; 
        public List<SubjectDetails> SubjectDetails { get; set; } = new();
        public class SubjectCode
        {
            public string Name { get; set; }
            public string Code { get; set; }
            public string Description { get; set; }
            public string Time { get; set; }
        }
        protected override async Task OnInitializedAsync()
        {
            await Task.Delay(1000);
          
            IsLoading = false;

            var subject = new SubjectDetails
            {
                subject_code = "MATH102",
                subject_name = "Mathematics",
                subject_time = "08:00 AM - 09:30 AM",
                subject_desc = "Basic Mathematics"
            };
             await _teacherService.AddSubject(subject);

            await GetAllSubject();
            StateHasChanged();
            //var list = StudentServices.GetAllStudentsAsync();

        }
        public async Task GetAllSubject()
        {
          
        
            var sub = await _teacherService.GetAllSubjectsAsync();
            SubjectDetails.AddRange(sub);
        


            //subjectList.Add(new SubjectCode
            //{
            //    Name = "Mathematics",
            //    Code = "MATH101",
            //    Description = "Basic Mathematics",
            //    Time = "08:00 AM - 09:30 AM"
            //});
            //subjectList.Add(new SubjectCode
            //{
            //    Name = "Mathematics",
            //    Code = "MATH101",
            //    Description = "Basic Mathematics",
            //    Time = "08:00 AM - 09:30 AM"
            //});
            //subjectList.Add(new SubjectCode
            //{
            //    Name = "Mathematics",
            //    Code = "MATH101",
            //    Description = "Basic Mathematics",
            //    Time = "08:00 AM - 09:30 AM"
            //});
            //subjectList.Add(new SubjectCode
            //{
            //    Name = "Physics",
            //    Code = "PHY101",
            //    Description = "Introduction to Physics",
            //    Time = "10:00 AM - 11:30 AM"
            //});
            //subjectList.Add(new SubjectCode
            //{
            //    Name = "Physics",
            //    Code = "PHY101",
            //    Description = "Science",
            //    Time = "10:00 AM - 11:30 AM"
            //});
            //subjectList.Add(new SubjectCode
            //{
            //    Name = "Physics",
            //    Code = "PHY101",
            //    Description = "Introduction to Physics",
            //    Time = "10:00 AM - 11:30 AM"
            //});
            //SubjectCodes.AddRange(subjectList); 
        }
    }
}