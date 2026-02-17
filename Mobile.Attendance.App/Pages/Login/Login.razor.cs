using Microsoft.AspNetCore.Components;

namespace Mobile.Attendance.App.Pages.Login
{
    public partial class Login
    {
        [Inject] public NavigationManager NavigationManager { get; set; }
      
        public void Route()
        {
            NavigationManager.NavigateTo("/home");
        }
    }
}