using Blazored.Toast.Services;
using CoursesProject.Core.Services;
using CoursesProject.Services;
using Microsoft.AspNetCore.Components;

namespace CoursesProject.Components.Pages;

public partial class ConfirmEmail : ComponentBase
{
    [Inject] public StudentService StudentService { get; set; } = null!;
    [Inject] public NavigationManager NavigationManager { get; set; } = null!;
    [Inject] public EmailService EmailService { get; set; } = null!;
    [Inject] public IToastService ToastService { get; set; } = null!;
    [Inject] public Services.UserService UserService { get; set; } = null!;
    public string ConfirmationCode { get; set; } = string.Empty;
    public string Error { get; set; } = string.Empty;

    public async Task DoConfirmEmail()
    {
        Error = "";
        var user = await UserService.GetLoggedInUserAsync();
        if (user is null)
        {
            NavigationManager.NavigateTo("/login");
            return;
        }
        
        if (user.ConfirmationCode == ConfirmationCode)
        {
            await StudentService.MarkEmailAsConfirmed(user.Oid);
            ToastService.ShowSuccess("Emailed Confirmed Successfully!");
            
            NavigationManager.NavigateTo("/");
        }
        else
        {
            ToastService.ShowError("Invalid Confirmation Code!");
            Error = "Invalid Confirmation Code";
        }
    }

    public async Task ReSendConfirmEmail()
    {
        var user = await UserService.GetLoggedInUserAsync();
        if (user is null)
        {
            NavigationManager.NavigateTo("/login");
            return;
        }

        await EmailService.SendConfirmationEmail(user.EmailAddress, user.ConfirmationCode);
        Error = "Confirmation Email Sent";
    }
}