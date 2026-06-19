using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CoursesProject.Components.Pages
{
    public class LogoutModel : PageModel
    {
        public IActionResult OnGet()
        {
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
            return Redirect("/");
        }
    }
}
