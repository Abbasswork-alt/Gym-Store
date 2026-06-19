using DevExpress.Xpo;

namespace CoursesProject.Core.Data;

public class CourseUser(Session session) : XPObject(session)
{

    public  string Title { get; set; }
    public  string Price { get; set; }
    
    public  string Rating { get; set; }
    public required string Category { get; set; }
    public  string Author { get; set; }
    public int InstructorId { get; set; }
    [Size(1024)]
    public string Description { get; set; }
    [Size(1024)]
    public  string courseGoals { get; set; }
    public bool enroll { get; set; } = false;
    //public bool isAdmin { get; set; }
    public string certifications { get; set; }

    public string level { get; set; }
    public string duration { get; set; }
    public string lessons { get; set; }

    public string quizzes { get; set; }
    public string graduation { get; set; }
    public string SecurePayment { get; set; }
    public string VideoPhysicalPath { get; set; }
    public string sub { get; set; }
    [Size(SizeAttribute.Unlimited)]
    public string? ImageBase64 { get; set; }




    //public required DateTime DateAdded { get; set; }
    //public DateTime? DateModified { get; set; }
    //public required string ConfirmationCode { get; set; }
    //public required bool IsEmailConfirmed { get; set; }
    //public DateTime? EmailConfirmedDateTime { get; set; }
}