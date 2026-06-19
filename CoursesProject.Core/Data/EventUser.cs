using DevExpress.Xpo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoursesProject.Core.Data;

public class EventUser(Session session) : XPObject(session)
{
    public  string Title { get; set; }
    public  string location  { get; set; }
    public  string date { get; set; }
    public string duration { get; set; }
    public  string sub  { get; set; }
    public string lessons { get; set; }
    public  string Category { get; set; }
    public  string Price { get; set; }
    
    public  string Author { get; set; }
    public int InstructorId { get; set; }
    public string Description { get; set; }
    public  string courseGoals { get; set; }

    public string googlemap { get; set; }

    public bool enroll { get; set; } = false;
    //public bool isAdmin { get; set; }
    public string certifications { get; set; }

    public string startupTime { get; set; }

    public string quizzes { get; set; }
    public string graduation { get; set; }
    public string SecurePayment { get; set; }
    [Size(SizeAttribute.Unlimited)]
    public string? ImageBase64 { get; set; }


}

