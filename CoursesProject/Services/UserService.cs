using System.Security.Claims;
using CoursesProject.Core.Data;
using CoursesProject.Core.Services;
using Microsoft.AspNetCore.Components.Authorization;

namespace CoursesProject.Services;

public class UserService(AuthenticationStateProvider authenticationStateProvider, StudentService studentService)
{

    public AuthenticationStateProvider AuthenticationStateProvider { get; } = authenticationStateProvider;
    public StudentService StudentService { get; } = studentService;

    public async Task<StudentUser?> GetLoggedInUserAsync()
    {
        var authState = await AuthenticationStateProvider.GetAuthenticationStateAsync();
        var authUser = authState.User;
        var sid = authUser.Claims.FirstOrDefault(x => x.Type == ClaimTypes.Sid)?.Value;
        if (sid is null)
            return null;
        var userId = int.Parse(sid);
        return await StudentService.Get(userId);
    }
}