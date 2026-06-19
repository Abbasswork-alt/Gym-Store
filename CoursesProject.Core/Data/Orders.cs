using DevExpress.Xpo;

namespace CoursesProject.Core.Data;

public class Orders(Session session) : XPObject(session)
{
    public int UserId { get; set; }
    public string ExpDate { get; set; }
    public decimal Price { get; set; }
    public required DateTime DateAdded { get; set; }
    public int CourseId { get; set; }
    public bool IsPaid { get; set; }
    public DateTime? PaidDate { get; set; }
}