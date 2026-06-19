//using System.Security.Claims;
//using CoursesProject.Core.Data;
//using CoursesProject.Core.Services;
//using Microsoft.AspNetCore.Components.Authorization;

//namespace CoursesProject.Services;

using CoursesProject.Core.Data;
using CoursesProject.Core.Services;
using DevExpress.Xpo;
using Microsoft.AspNetCore.Components;

public class UserServices(
    IDataLayer dataLayer,
    UnitOfWork readUnitOfWork, StudentService studentService, NavigationManager navigationManager) : BaseService(dataLayer, readUnitOfWork)
{
    public StudentService StudentService { get; } = studentService;
    public NavigationManager NavigationManager { get; } = navigationManager;

    public StudentUser? LoggedInUser { get; set; }

    public bool IsLoggedIn()
    {
        return LoggedInUser is not null;
    }

    public async Task SetLoggedInUser(int userId)
    {
        var user = await StudentService.Get(userId);
        LoggedInUser = user;
    }

    //public bool  NavigateToLoginIfNotLoggedIn()
    //{
    //    if (IsLoggedIn()) return true;
        
    //    NavigationManager.NavigateTo("/login", true);
    //    return false;

    //}
    public void Logout()
    {
        LoggedInUser = null;
    }
}