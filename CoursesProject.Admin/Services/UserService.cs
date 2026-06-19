using System.Security.Claims;
using CoursesProject.Core.Data;
using CoursesProject.Core.Services;
using Microsoft.AspNetCore.Components.Authorization;

namespace CoursesProject.Admin.Services;

public class UserService(AuthenticationStateProvider authenticationStateProvider, AdminUserService adminUserService)
{
    
    public AuthenticationStateProvider AuthenticationStateProvider { get; } = authenticationStateProvider;
    public AdminUserService AdminUserService { get; } = adminUserService;

    public async Task<AdminUser?> GetLoggedInUserAsync()
    {
        var authState = await AuthenticationStateProvider.GetAuthenticationStateAsync();
        var authUser = authState.User;
        var sid = authUser.Claims.FirstOrDefault(x => x.Type == ClaimTypes.Sid)?.Value;
        if (sid is null)
            return null;
        var userId = int.Parse(sid);
        return await AdminUserService.Get(userId);
    }
}