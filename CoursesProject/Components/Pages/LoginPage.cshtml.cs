using System.Security.Claims;
using CoursesProject.Core.Services;
using CoursesProject.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CoursesProject.Components.Pages;

public class LoginPage(StudentService studentService) : PageModel
{
    public StudentService StudentService { get; } = studentService;

    [FromQuery(Name = "email")] public string Email { get; set; }
    [BindProperty] public string UserName { get; set; }

    [BindProperty] public string Password { get; set; }

    [BindProperty] public string Error { get; set; }

    [BindProperty] public bool DoRedirToMainSite { get; set; }

    public string ReturnUrl { get; set; }

    public async Task OnGetAsync()
    {
        if (!string.IsNullOrEmpty(Email))
            UserName = Email;
    }
    //protected override async Task OnInitializedAsync(UserService userService)
    //{
    //    var user = await userService.GetLoggedInUserAsync();
    //    IsLoggedIn = user is not null;

    //}


    public bool IsLoggedIn { get; set; } = false;
    private string? SearchTerm { get; set; }



    public async Task<IActionResult> OnPostAsync()
    {
        Error = "";
        try
        {
            // Clear the existing external cookie
            HttpContext
                .SignOutAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme).Wait();
        }
        catch
        {
            //swallow exception because we don't care if the sign-out fails or not, for now.
        }


        try
        {
            var isValid = await StudentService.IsCredentialsValid(UserName, Password);
            if (isValid)
            {
                var user = await StudentService.Get(UserName);

                var claims = new List<Claim>
                {
                    new(ClaimTypes.Name, UserName),
                    new(ClaimTypes.Sid, user.Oid.ToString())
                };

                var claimsIdentity = new ClaimsIdentity(
                    claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var authProperties = new AuthenticationProperties
                {
                    IsPersistent = true,
                    RedirectUri = Request.Host.Value
                };

                var cP = new ClaimsPrincipal(claimsIdentity);
                HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme, cP, authProperties).Wait();

                if (user.IsEmailConfirmed)
                {
                    DoRedirToMainSite = true;
                    Error = "Login Success. Redirecting to main Page";
                    return Redirect("/");
                }
                else
                {
                    Error = "Login Success. Redirecting to main Page";
                    return Redirect("/confirm-email");
                }
            }

            Error = $"Invalid Credentials or Account is locked! ";
            return Page();
        }
        catch (Exception ex)
        {
            Error = $"Invalid Credentials! {ex.Message}";
            return Page();
        }
    }
}