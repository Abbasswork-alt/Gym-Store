using DevExpress.Xpo;

namespace CoursesProject.Core.Data
{
    public class EnrolledCourses(Session session) : XPObject(session)
    {
        public required int UserId { get; set; }
        public required CourseUser Course  { get; set; }
        public bool enroll { get; set; } = false;
    }
}
