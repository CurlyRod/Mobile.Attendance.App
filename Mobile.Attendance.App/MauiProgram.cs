using Microsoft.Extensions.Logging;
using Mobile.Attendance.App.Data;
using Mobile.Attendance.App.Services;

namespace Mobile.Attendance.App
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                });

            builder.Services.AddMauiBlazorWebView();

#if DEBUG
    		builder.Services.AddBlazorWebViewDeveloperTools();
    		builder.Logging.AddDebug();
#endif

            builder.Services.AddSingleton<WeatherForecastService>();
            builder.Services.AddSingleton<DatabaseService>();
            builder.Services.AddSingleton<StudentService>();
            builder.Services.AddSingleton<TeacherService>();

            return builder.Build();
        }
    }
}
