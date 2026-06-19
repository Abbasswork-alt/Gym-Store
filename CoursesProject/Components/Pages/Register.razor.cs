using Blazored.Toast.Services;
using CoursesProject.Core.Services;
using Microsoft.AspNetCore.Components;

namespace CoursesProject.Components.Pages;

public partial class Register : ComponentBase
{
    [Inject] public StudentService StudentService { get; set; } = null!;
    [Inject] public EmailService EmailService { get; set; } = null!;
    [Inject] public IToastService ToastService { get; set; } = null!;
    [Inject] public NavigationManager NavigationManager { get; set; } = null!;

    private string _firstName = string.Empty;
    private string _lastName = string.Empty;
    private string _email = string.Empty;
    private string _password = string.Empty;
    private string _confirmPassword = string.Empty;
    private string _error = string.Empty;

    public async Task RegisterStudentUser()
    {
        if (string.IsNullOrWhiteSpace(_firstName) || string.IsNullOrWhiteSpace(_lastName) ||
            string.IsNullOrWhiteSpace(_email) || string.IsNullOrWhiteSpace(_password) ||
            string.IsNullOrWhiteSpace(_confirmPassword))
        {
            _error = "All fields are required!";
            return;
        }

        if (_password != _confirmPassword)
        {
            _error = "Passwords do not match!";
            return;
        }

        var existingUser = await StudentService.Get(_email);
        if (existingUser is not null)
        {
            _error = "Email already in use!";
            return;
        }

        var newUser = await StudentService.Add(_firstName, _lastName, _email, _password);
        try
        {
            await EmailService.SendConfirmationEmail(_email, newUser.ConfirmationCode);
        }
        catch (Exception ex)
        {
            _error = $"Failed to send email. Error: {ex.Message}";
        }

        ToastService.ShowSuccess("You have Registered Successfully. An confirmation email has been sent to you!");
        NavigationManager.NavigateTo("/login", true);
    }
}