using DevExpress.Xpo;

namespace CoursesProject.Core.Data;

public class StudentUser(Session session) : XPObject(session)
{
    public  string FirstName { get; set; }
    public  string LastName { get; set; }
    public  string EmailAddress { get; set; }
    [Size(1024)]
    public  string Password { get; set; }
    public  DateTime DateAdded { get; set; }
    public DateTime? DateModified { get; set; }
    public  string ConfirmationCode { get; set; }
    public  bool IsEmailConfirmed { get; set; }
    public DateTime? EmailConfirmedDateTime { get; set; }
    public string CreditCardCredentials { get; set; }
    public string EnrolledCourses { get; set; }


}