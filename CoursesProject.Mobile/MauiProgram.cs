using CoursesProject.Core.Data;
using CoursesProject.Core.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace CoursesProject.Mobile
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

            builder.Services.AddScoped<StudentService>();
            builder.Services.AddScoped<EmailService>();
            builder.Services.AddScoped<CourseService>();
            builder.Services.AddScoped<OrderServices>();
            builder.Services.AddScoped<InstructorService>();
            builder.Services.AddScoped<EnrollmentService>();
            builder.Services.AddScoped<TrackWorkOuts>();
            builder.Services.AddSingleton<UserServices>();
          

            builder.Services.AddXpoDefaultDataLayer(ServiceLifetime.Singleton, dl => dl
        .UseConnectionString("XpoProvider=MSSqlServer;server=35.166.71.158;Initial Catalog=CoursesProject;user id=cpuser;password=1234567")
        .UseThreadSafeDataLayer(true)
        .UseAutoCreationOption(DevExpress.Xpo.DB.AutoCreateOption
            .DatabaseAndSchema) // Remove this line if the database already exists
        .UseEntityTypes(typeof(StudentUser), typeof(CourseUser), typeof(Orders), typeof(Instructors), typeof(EnrolledCourses),typeof(TrackWorkOut))); // Pass all of your persistent object types to this method.
            
            builder.Services.AddXpoDefaultUnitOfWork();

            builder.Services.AddMauiBlazorWebView();

#if DEBUG
    		builder.Services.AddBlazorWebViewDeveloperTools();
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
