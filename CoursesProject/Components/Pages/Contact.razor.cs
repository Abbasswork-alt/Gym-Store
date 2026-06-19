
using CoursesProject.Core.Data;
using CoursesProject.Core.Services;
using Microsoft.AspNetCore.Components;

namespace CoursesProject.Components.Pages
{
    public partial class Contact

    {
        [Parameter] public int InstructorId { get; set; }
        [Inject] public InstructorService InstructorService { get; set; } = null!;
        [Inject] public EmailService EmailService { get; set; } = null!;

        public string QContactName { get; set; } = string.Empty;
        public string QContactEmail { get; set; } = string.Empty;
        public string QContactPhone { get; set; } = string.Empty;
        public string QContactTopic { get; set; } = string.Empty;
        public string QContactMessage { get; set; } = string.Empty;
        public string QContactResult { get; set; } = string.Empty;
        public string QContactError { get; set; } = string.Empty;

        private Instructors? Instructor { get; set; }

        protected override async Task OnInitializedAsync()
        {
            //QContactResult = "test2";
            //QContactError = "test";
            Instructor = await InstructorService.Get(InstructorId);

        }

        public async Task SendQuickContact()
        {
            QContactError = "";
            QContactResult = "";
            if (string.IsNullOrWhiteSpace(QContactEmail))
            {
                QContactError = "All Fields are Required!";
                return;
            }
            await EmailService.SendQuickContactToBecome(QContactName, QContactEmail,  QContactTopic, QContactMessage);
            QContactResult = "Contact Request Sent!";
        }

    }
}

