using DevExpress.Xpo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace CoursesProject.Core.Data
{
    public class TrackWorkOut(Session session) : XPObject(session)
    {
        public int UserID { get; set; }
        public DateTime Date { get; set; }
        public string MuscleGroup { get; set; }
        public int Sets { get; set; }
        public int Reps { get; set; }
        public double Weights { get; set; }

        
    }
}
