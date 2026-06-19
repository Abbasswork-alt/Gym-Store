using Blazored.Toast.Services;
using CoursesProject.Core.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Mvc;

namespace CoursesProject.Components.Pages

{
    public partial class Profile : ComponentBase

    {
        [Inject] public StudentService StudentService { get; set; } = null!;

        [Inject] public NavigationManager NavigationManager { get; set; } = null!;
        [Inject] public Services.UserService UserService { get; set; } = null!;

        private string _firstName = string.Empty;
        private string _lastName = string.Empty;
        private string _email = string.Empty;
        private string _currentPassword = string.Empty;
        private string _newPassword = string.Empty;
        private string _confirmPassword = string.Empty;
        private string _error = string.Empty;
        private string _message = string.Empty;
        private string _creditcard = string.Empty;

        protected override async Task OnInitializedAsync()
        {
            var user = await UserService.GetLoggedInUserAsync();
            _firstName = user!.FirstName;
            _lastName = user.LastName;
            _email = user.EmailAddress;
            _creditcard = user.CreditCardCredentials;
        }

        public async Task UpdateUserProfile()
        {
            _error = string.Empty;
            _message = string.Empty;
            if (string.IsNullOrWhiteSpace(_firstName) || string.IsNullOrWhiteSpace(_lastName) ||
                string.IsNullOrWhiteSpace(_email))
            {
                _error = "All fields are required!";
                return;
            }

            if (!string.IsNullOrWhiteSpace(_currentPassword))
            {
                if ((string.IsNullOrWhiteSpace(_newPassword) || string.IsNullOrWhiteSpace(_confirmPassword)))
                {
                    _error = "New Password and Confirm new Password are required!";
                    return;
                }

                if (_newPassword != _confirmPassword)
                {
                    _error = "Passwords do not match";
                    return;
                }

                var isCurrentPasswordValid = await StudentService.IsCredentialsValid(_email, _currentPassword);
                if (!isCurrentPasswordValid)
                {
                    _error = "Current Password is not valid";
                    return;
                }
            }

            var user = await UserService.GetLoggedInUserAsync();

            await StudentService.EditProfile(user.Oid, _firstName, _lastName, _email, _newPassword, _creditcard);
            _message = "Profile updated ";
        }
    }
}