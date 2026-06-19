using CoursesProject.Core.Data;
using CoursesProject.Core.Services;
using CoursesProject.Services;
using Microsoft.AspNetCore.Components;


namespace CoursesProject.Components.Pages
{

    public partial class CourseDetails 
    {
        [Parameter] public int CourseId { get; set; }
        [Inject] public CourseService CourseService { get; set; } = null!;
        [Inject] public InstructorService InstructorService { get; set; } = null!;

        
        public string CoursetTitle { get; set; } = string.Empty;
        public string CourseAuthor { get; set; } = string.Empty;
        public string CoursePrice { get; set; } = string.Empty;
        public string CourseRating { get; set; } = string.Empty;
        public string CourseCategory { get; set; } = string.Empty;
        public string CoursetError { get; set; } = string.Empty;
        public Instructors? CourseInstructor { get; set; }
        public bool IsEnroled { get; set; }

        [Inject] public UserService UserService { get; set; } = null!;
        [Inject] public EnrollmentService EnrollmentService { get; set; } = null!;
        private CourseUser? Course { get; set; }
        private StudentUser? CurrentUser { get; set; }
        protected override async Task OnInitializedAsync()
        {
            //QContactResult = "test2";
            //QContactError = "test";
            var user = await UserService.GetLoggedInUserAsync();
            Course = await CourseService.Get(CourseId);

            CurrentUser = await UserService.GetLoggedInUserAsync();
            if (CurrentUser == null)
            {
                NavigationManager.NavigateTo("/login");
                return;
            }


            CourseInstructor = await InstructorService.Get(Course.InstructorId);
            IsEnroled = EnrollmentService.IsEnrolled(user.Oid, Course.Oid);
      
        
        }

        public async Task SendQuickContact()
        {
            //CoursetError = "";
            //if (string.IsNullOrWhiteSpace(CoursetError))
            //{
            //    QContactError = "All Fields are Required!";
            //    return;
            //}
            //await EmailService.SendQuickContactToInstructor(Instructor.Email, QContactName, QContactEmail, QContactPhone, QContactTopic, QContactMessage);
            //QContactResult = "Contact Request Sent!";
        }
    }
}