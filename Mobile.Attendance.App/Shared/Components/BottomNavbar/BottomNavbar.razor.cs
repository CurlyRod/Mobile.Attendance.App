using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Routing;
using MudBlazor;

namespace Mobile.Attendance.App.Shared.Components.BottomNavbar
{
    public partial class BottomNavbar
    {
        [Inject] private NavigationManager NavigationManager { get; set; } = default!;
        public IEnumerable<MenuBarItem> MenuBar { get; set; }
        private string currentRoute;
        public bool IsActive { get; set; } = false;
        public class MenuBarItem
        {
            public string TabName { get; set; } = default!;
            public string Link { get; set; } = default!;
            public string Icon { get; set; }
            public MudBlazor.Size IconSize { get; set; } = MudBlazor.Size.Medium;
            public MudBlazor.Color Color { get; set; } = MudBlazor.Color.Default;
          
        }
        protected override async Task OnInitializedAsync()
        {
            await RenderMenuItems();
            currentRoute = NavigationManager.Uri;
            NavigationManager.LocationChanged += HandleLocationChanged;
        }
        public async Task RenderMenuItems()
        {
            MenuBar = new List<MenuBarItem>()
            {
                new MenuBarItem  { TabName = "", Link = "/login", Icon = Icons.Material.Filled.Home ,  IconSize = default },
                new MenuBarItem  { TabName = "", Link = "/home", Icon = Icons.Material.Filled.CalendarMonth , IconSize = default },
                new MenuBarItem  { TabName = "", Link = "homes", Icon = Icons.Material.Filled.LibraryBooks , IconSize = default },
                new MenuBarItem  { TabName = "/teacher", Link = "/teacher/subject", Icon = Icons.Material.Filled.People ,  IconSize = default },
            };
            await Task.CompletedTask;
            
        }
        private void HandleLocationChanged(object sender, LocationChangedEventArgs e)
        {
            currentRoute = e.Location;
            StateHasChanged();
        }
        public void OnRoute(string url)
        {
            if (url != "/add-task-modal")
            {
                NavigationManager.NavigateTo(url);
            }
        }
        public bool IsVisible()
        {
           
            var normalized = currentRoute.TrimEnd('/');
            return !normalized.EndsWith("onboarding", StringComparison.OrdinalIgnoreCase);
        }
        private bool IsTabActive(string tabRoute)
        {
            var current = currentRoute.TrimEnd('/');
            var tab = tabRoute.TrimEnd('/');
            return current.Equals(tab, StringComparison.OrdinalIgnoreCase);
        }

    }
}