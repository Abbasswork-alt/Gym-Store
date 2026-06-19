using CoursesProject.Core.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Mvc.RazorPages;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.ServiceModel.Channels;
using CoursesProject.Core.Data;
using System.Reflection.Emit;
using CoursesProject.Services;

namespace CoursesProject.Components.Pages
{

    public partial class Home : ComponentBase
    {

        [Inject] public CourseService CourseService { get; set; } = null!;
        [Inject] public EventServices eventService { get; set; }

        public string[] Categories { get; set; } = Array.Empty<string>();

        public string price = string.Empty;
        private string author = string.Empty;
        private string title = string.Empty;
        private string rating = string.Empty;



        // Static method to initialize and return two sample books



        protected override async Task OnInitializedAsync()
        {

            //var course = await CourseService.Get(1);
            //    price = course.Price;
            //    author = course.Author;
            //    title = course.Title;
            //    rating= course.Rating;

            //course.Category = "Diet";
            //course.Picture = "course1.jpg";
            //course.Rating = "4.2";
            //course.Title = " Intro to Diet building";
            //  course.Price = "15.99";
            //course.Author = "jaafar";
            //     course.Description = "this courses is an intro for every person who is intresed in building a healther body and have contrall more over his diet ",
            //    course.courseGoals = "how every food type functions in the body \n" +
            //    "how to sedual your snake timeing based in your goals "
            //    ;
            //    course.level = "easy";
            //    course.duration = "2hours";
            //    course.lessons = "52";
            //    course.quizzes = "3";
            //    course.certifications = "yes";
            //    course.graduation = "300";
            //    course.SecurePayment = "";

            //await eventService.AddSampleEvent();

            string Category = "Diet";
            string Rating = "4.8";
            string Title = " Intro to Diet building";
            string Price = "15.99";
            string Author = "jaafar";
            string Description = "this courses is an intro for every person who is intresed in building a healther body and have contrall more over his diet "; string courseGoals = "how every food type functions in the body \n" + "how to sedual your snake timeing based in your goals ";
            string level = "easy";
            string duration = "2hours";
            string lessons = "52";
            string quizzes = "3";
            string certifications = "yes";
            string graduation = "300";
            string SecurePayment = "";

           //await CourseService.Add(Title, Author, Price, Rating, Category, Picture, Description, courseGoals, level, duration, lessons, quizzes, certifications, graduation, SecurePayment);
            //return await CourseService.GetCourse(cid); // Assuming GetCourses() returns a list of courses

            {
                //await CourseService.AddSampleCourse();
               
                var allCourses = await CourseService.GetCourses(); // Assuming GetCourses() returns a list of courses
                Categories = allCourses.Select(x => x.Category).Distinct().ToArray();

            }
            //{


            //    //var user = await UserService.GetLoggedInUserAsync();

            //    await StudentService.GetCourses();

        }
        [Inject] public EmailService EmailService { get; set; } = null!;

        public string QContactEmail { get; set; } = string.Empty;
       
        public string QContactError { get; set; } = string.Empty;
        public async Task SendQuickContact()
        {
            QContactError = "";

            if (string.IsNullOrWhiteSpace(QContactEmail))
            {
                QContactError = "All Fields are Required!";
                return;
            }
            await EmailService.SendQuickContactToSub( QContactEmail);
           
        }
    }
}
    
