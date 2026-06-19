using DevExpress.Xpo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoursesProject.Core.Data
{

    public class FAQUser(Session session) : XPObject(session)
    {
        public string question { get; set; }
        public string asnsware { get; set; }


    }
}
