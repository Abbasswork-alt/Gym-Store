using DevExpress.Xpo;

namespace CoursesProject.Core.Data
{
    public class Instructors(Session session) : XPObject(session)
    {
        public string Name { get; set; }
        public string Lastname { get; set; }
        
        [Size(1024)]
        public  string Descrip { get; set; }
        public  string Email { get; set; }
        public  string PhoneNumber { get; set; }
        public  string Work { get; set; }

        public string skill1 { get; set; }
        public string skill2 { get; set; }
        public string skill3 { get; set; }
        public string skill4 { get; set; }

        public int sk1 { get; set; }
        public int sk2 { get; set; }
        public int sk3 { get; set; }
        public int sk4 { get; set; }
        
        [Size(SizeAttribute.Unlimited)]
        public string? ImageBase64 { get; set; }

    }
}
