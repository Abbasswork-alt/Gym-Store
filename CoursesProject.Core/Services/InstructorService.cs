using System.Security.Claims;
using System.Xml.Linq;
using CoursesProject.Core.Data;
using DevExpress.Xpo;
namespace CoursesProject.Core.Services
{

    public class InstructorService(
        IDataLayer dataLayer,
        UnitOfWork readUnitOfWork) : BaseService(dataLayer, readUnitOfWork)
    {

        public async Task<Instructors> Get(string Email)
        {
            var query = ReadUnitOfWork.Query<Instructors>().Where(x => x.Email == Email);
            return await query.FirstOrDefaultAsync();
        }

        public async Task<Instructors> Get(int cid)
        {
            var query = ReadUnitOfWork.Query<Instructors>().Where(x => x.Oid == cid);
            var inst = await query.FirstOrDefaultAsync();
            return inst;
        } 
        
        public async Task<Instructors> Get(UnitOfWork uow,int cid)
        {
            var query = uow.Query<Instructors>().Where(x => x.Oid == cid);
            var inst = await query.FirstOrDefaultAsync();
            return inst;
        }
        
        public async Task<Instructors[]> GetAll()
        {
            var query = ReadUnitOfWork.Query<Instructors>();
            var inst = await query.Where(i => i != null).ToArrayAsync();
            return inst;
        }
        public async Task DeleteInst(int oid)
        {
            var inst = await Get(oid);
            await ReadUnitOfWork.DeleteAsync(inst);
            await ReadUnitOfWork.CommitChangesAsync();
        }


        //public async Task<StudentUser?> GetLoggedInUserAsync()
        //{
        //    var authState = await AuthenticationStateProvider.GetAuthenticationStateAsync();
        //    var authUser = authState.User;
        //    var sid = authUser.Claims.FirstOrDefault(x => x.Type == ClaimTypes.Sid)?.Value;
        //    if (sid is null)
        //        return null;
        //    var userId = int.Parse(sid);
        //    return await Get(userId);
        //}

        public async Task<Instructors> Add(string name, string lname, string des, string email, string phonenumber, string work, string skill1, string skill2, string skill3, string skill4, int sk1 , int sk2, int sk3, int sk4 )
        {
            var rnd = new Random();
            using var uow = CreateModificationUnitOfWork();
            var newInst = new Instructors(uow)
            {
             Name= name,
             Lastname=lname,
             
             Descrip=des,
             Email=email,
             PhoneNumber=phonenumber,
             Work=work,
             skill1 = skill1,
             skill2 = skill2,
             skill3 = skill3,
             skill4 = skill4,
             sk1=sk1,
             sk2=sk2,
             sk3=sk3,
             sk4=sk4

            };

            await uow.CommitChangesAsync();

            return newInst;
        }



        //public async Task<List<Instructors>> GetCourse(int courseId)
        //{
        //   using var uow = CreateModificationUnitOfWork(); // Assuming this method creates a modification unit of work
        //  var query = uow.Query<Instructors>().Where(course => course.Oid == courseId);
        //   var courses = await query.ToListAsync();
        //   return courses;
        //}



        public async Task<List<Instructors>> GetInst()
        {
            using var uow = CreateModificationUnitOfWork(); // Assuming this method creates a modification unit of work
            var inst = await uow.Query<Instructors>().ToListAsync();
            return inst;
        }

        public async Task<Instructors> AddSampleInstructors()
        {
            using var uow = CreateModificationUnitOfWork();

            // Sample course data
            var sampleCourse = new Instructors(uow)
            {
                Name = "Jaafar",
                Lastname = "Safawi",
                Email = "jsafawi2001@gmail.com",
                Descrip = "Welcome to a journey of transformation and vitality! At our practice, we don't just mend bodies; we sculpt resilience and unlock potential. Our team of dedicated physical therapists is committed to guiding you through personalized programs tailored to your needs, ensuring every step brings you closer to your goals. Whether you're recovering from injury, enhancing athletic performance, or seeking to optimize your mobility, we're here to empower you with knowledge, support, and the latest therapeutic techniques. Embrace the path to a stronger, healthier you with us by your side. ",
                PhoneNumber = "+961 78972772",
                Work="BodyBuilding"
            };

            // Commit changes to the database
            await uow.CommitChangesAsync();

            return sampleCourse;
        }

    }


}
