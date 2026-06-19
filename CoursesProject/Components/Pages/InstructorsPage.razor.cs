using CoursesProject.Core.Services;
using Microsoft.AspNetCore.Components;

namespace CoursesProject.Components.Pages
{
    public partial class InstructorsPage : ComponentBase
    {
        [Inject] public InstructorService InstructorService { get; set; } = null!;

        //public string[] Categories { get; set; } = Array.Empty<string>();

        //public string price = string.Empty;
        //private string author = string.Empty;
        //private string title = string.Empty;
        //private string rating = string.Empty;



        // Static method to initialize and return two sample books



        protected override async Task OnInitializedAsync()
        {
            //    var course = await CourseService.Get(1);
            //    price = course.Price;
            //    author = course.Author;
            //    title = course.Title;
            //    rating= course.Rating;

            //    Courses.Add(course);
            //return await CourseService.GetCourse(cid); // Assuming GetCourses() returns a list of courses


            //await InstructorService.AddSampleInstructors();

            //var allInst = await InstructorService.GetInst(); // Assuming GetCourses() returns a list of courses
            //Categories = allInst;


        }
        //{


        //    //var user = await UserService.GetLoggedInUserAsync();

        //    await StudentService.GetCourses();




    }
}
