using Blazored.Modal;
using Blazored.Toast;
using CoursesProject.Components;
using CoursesProject.Core.Data;
using CoursesProject.Core.Services;
using CoursesProject.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Stripe;



var builder = WebApplication.CreateBuilder(args);


StripeConfiguration.ApiKey = builder.Configuration["Stripe:SecretKey"];

builder.Services.AddRazorPages(opt => opt.Conventions.ConfigureFilter(new IgnoreAntiforgeryTokenAttribute())).WithRazorPagesRoot("/Components/Pages");

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(CookieAuthenticationDefaults.AuthenticationScheme);


builder.Services.AddControllers();
// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddScoped<StudentService>();
builder.Services.AddScoped<EmailService>();
builder.Services.AddScoped<CourseService>();
builder.Services.AddScoped<OrderServices>();
builder.Services.AddScoped<InstructorService>();
builder.Services.AddScoped<EnrollmentService>();
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<EventServices>();
builder.Services.AddScoped<FaqService>();


builder.Services.AddXpoDefaultDataLayer(ServiceLifetime.Singleton, dl => dl
        .UseConnectionString(builder.Configuration.GetConnectionString("DbConnectionString"))
        .UseThreadSafeDataLayer(true)
        .UseAutoCreationOption(DevExpress.Xpo.DB.AutoCreateOption
            .DatabaseAndSchema) // Remove this line if the database already exists
        .UseEntityTypes(typeof(StudentUser), typeof(CourseUser), typeof(Orders), typeof(Instructors),typeof(EnrolledCourses)
        , typeof(EventUser), typeof(FAQUser)
        )); // Pass all of your persistent object types to this method.

         // Pass all of your persistent object types to this method.

builder.Services.AddXpoDefaultUnitOfWork();
builder.Services.AddBlazoredToast();
builder.Services.AddBlazoredModal();


var app = builder.Build();



// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();
app.MapControllers();
app.MapRazorPages();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();