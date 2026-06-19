using CoursesProject.Core.Data;
using CoursesProject.Core.Services;
using Microsoft.AspNetCore.Components;
using CoursesProject.Services;

namespace CoursesProject.Components.Pages
{
    public partial class EventDetails
    {

        [Parameter] public int EventId { get; set; }
        [Inject] public EventServices EventService { get; set; } = null!;
        [Inject] public InstructorService InstructorService { get; set; } = null!;


        public string EventTitle { get; set; } = string.Empty;
        public string EventAuthor { get; set; } = string.Empty;
        public string EventPrice { get; set; } = string.Empty;
        public string EventRating { get; set; } = string.Empty;
        public string EventCategory { get; set; } = string.Empty;
        
        public string EventtError { get; set; } = string.Empty;
        public Instructors? CourseInstructor { get; set; }

        private EventUser? events { get; set; }
        protected override async Task OnInitializedAsync()
        {
            //QContactResult = "test2";
            //QContactError = "test";
            events = await EventService.Get(EventId);
            CourseInstructor = await InstructorService.Get(events.InstructorId);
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



    
       
