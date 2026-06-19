using System.Security.Claims;
using CoursesProject.Core.Data;
using DevExpress.Xpo;
namespace CoursesProject.Core.Services
{

    public class EnrollmentService(
        IDataLayer dataLayer,
        UnitOfWork readUnitOfWork) : BaseService(dataLayer, readUnitOfWork)
    {

        public async Task<EnrolledCourses> Get()
        {
            var query = ReadUnitOfWork.Query<EnrolledCourses>();
            return await query.FirstOrDefaultAsync();
        }

        //public async Task<CourseUser> Get(int cid)
        //{
        //    var query = ReadUnitOfWork.Query<CourseUser>().Where(x => x.Oid == cid);
        //    var course = await query.FirstOrDefaultAsync();
        //    return course;
        //}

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

     

        public async Task Add(int Uid,int courseId)
        {
            var rnd = new Random();
            using var uow = CreateModificationUnitOfWork();

            var course = await uow.Query<CourseUser>().Where(x => x.Oid == courseId).FirstAsync();
            var isExist = await uow.Query<EnrolledCourses>().Where(x => x.UserId == Uid && x.Course.Oid == courseId).FirstOrDefaultAsync();
            if (isExist is null)
            {
                var Usercourse = new EnrolledCourses(uow)
                {
                    UserId = Uid,
                    Course = course,
                    enroll = true

                };

                await uow.CommitChangesAsync();
            }

        }

        public bool IsEnrolled(int userId, int courseId)
        {
            using var uow = CreateModificationUnitOfWork();
            var result = uow.Query<EnrolledCourses>().Where(x => x.UserId == userId && x.Course.Oid == courseId).Any();
            return result;
        }
        public async Task<List<EnrolledCourses>> GetEnrolledCourses(int userId)
        
        
        {
            using var uow = CreateModificationUnitOfWork(); // Assuming this method creates a modification unit of work
            var courses = await uow.Query<EnrolledCourses>().Where(x=>x.UserId == userId).ToListAsync();
            return courses;
        }


        //    public async Task<List<CourseUser>> GetCourse(int courseId)
        //    {
        //        using var uow = CreateModificationUnitOfWork(); // Assuming this method creates a modification unit of work
        //        var query = uow.Query<CourseUser>().Where(course => course.Oid == courseId);
        //        var courses = await query.ToListAsync();
        //        return courses;
        //    }



        //    public async Task<List<CourseUser>> GetCourses()
        //    {
        //        using var uow = CreateModificationUnitOfWork(); // Assuming this method creates a modification unit of work
        //        var courses = await uow.Query<CourseUser>().ToListAsync();
        //        return courses;
        //    }

        //    public async Task<CourseUser> AddSampleCourse()
        //    {
        //        using var uow = CreateModificationUnitOfWork();

        //        // Sample course data
        //        var sampleCourse = new CourseUser(uow)
        //        {
        //            Category = "PT",
        //            Picture = "course1.jpg",
        //            Rating = "4.5",
        //            Title = " Intro to PT",
        //            Price = "50.99",
        //            Author = "Abbass"
        //        };

        //        // Commit changes to the database
        //        await uow.CommitChangesAsync();

        //        return sampleCourse;
        //    }



    }


}
