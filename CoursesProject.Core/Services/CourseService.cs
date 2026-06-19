using System.ComponentModel;
using System.Reflection.Emit;
using System.Security.Claims;
using CoursesProject.Core.Data;
using DevExpress.Xpo;
namespace CoursesProject.Core.Services
{

    public class CourseService(
        IDataLayer dataLayer,
        UnitOfWork readUnitOfWork) : BaseService(dataLayer, readUnitOfWork)
    {

        public async Task<CourseUser> Get(string Category)
        {
            var query = ReadUnitOfWork.Query<CourseUser>().Where(x => x.Category == Category);
            return await query.FirstOrDefaultAsync();
        }
        
        public async Task<CourseUser[]> GetAll()
        {
            var query = ReadUnitOfWork.Query<CourseUser>();
            return await query.ToArrayAsync();
        }

        public async Task<CourseUser> Get(int cid)
        {
            var query = ReadUnitOfWork.Query<CourseUser>().Where(x => x.Oid == cid);
            var course = await query.FirstOrDefaultAsync();
            return course;
        }

        public async Task<CourseUser> Get(UnitOfWork uow, int cid)
        {
            var query = uow.Query<CourseUser>().Where(x => x.Oid == cid);
            var course = await query.FirstOrDefaultAsync();
            return course;
        }

        public async Task<CourseUser[]> GetByInstructor(int instructorId)
        {
            var query = ReadUnitOfWork.Query<CourseUser>().Where(x => x.InstructorId == instructorId);
            var course = await query.ToArrayAsync();
            return course;
        }

        public async Task DeleteCourse(int oid)
        {
            var course = await Get(oid);
            await ReadUnitOfWork.DeleteAsync(course);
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


        // The old Add functoin --------------------------------------------------------------------------

        //public async Task<CourseUser> Add(string Title, string author,string price, string rating, string Category, string Picture)
        //{
        //    var rnd = new Random();
        //    using var uow = CreateModificationUnitOfWork();
        //    var newCourse = new CourseUser(uow)
        //    {
        //       Category = Category,
        //       Picture = Picture,
        //       Rating = rating,
        //       Title = Title,
        //       Price = price,
        //       Author = author  


        //    };

        //    await uow.CommitChangesAsync();

        //    return newCourse;
        //}


        public async Task<CourseUser> Add(string Title, string author, string price, string rating, string Category,  string decription, string courseGoals, string level,string sub, string duration, string lessons, string quizzes, string certifications, string graduation, string SecurePayment)
        {
            var rnd = new Random();
            using var uow = CreateModificationUnitOfWork();
            var newCourse = new CourseUser(uow)
            {
                Category = Category,
                Rating = rating,
                Title = Title,
                Price = price,
                Author = author,
                Description = decription,
                courseGoals = courseGoals,
                level = level,
                duration = duration,
                lessons = lessons,
                quizzes = quizzes,
                certifications = certifications,
                graduation = graduation,
                SecurePayment = SecurePayment,
                sub = sub 

            };

            //public async Task<CourseUser> AddDetails(string level, string duration, string lessons, string quizzes, bool certifications, string graduation, string SecurePayment )
            //{
            //    var rnd = new Random();
            //    using var uow = CreateModificationUnitOfWork();
            //    var newCourseDetails = new CourseUser(uow)
            //    {
            //        Category = Category,
            //        Picture = Picture,
            //        Rating = rating,
            //        Title = Title,
            //        Price = price,
            //        Author = author,
            //        Description = decription,
            //        courseGoals = courseGoals


            //    };

            await uow.CommitChangesAsync();

            return newCourse;
        }


        public async Task<CourseUser> GetCourse(int courseId)
        {
            using var uow = CreateModificationUnitOfWork(); // Assuming this method creates a modification unit of work
            var query = uow.Query<CourseUser>().Where(course => course.Oid == courseId);
            var courses = await query.FirstOrDefaultAsync();
            return courses;
        }



        public async Task<List<CourseUser>> GetCourses()
        {
            using var uow = CreateModificationUnitOfWork(); // Assuming this method creates a modification unit of work
            var courses = await uow.Query<CourseUser>().ToListAsync();
            return courses;
        }

        //public async Task<CourseUser> AddSampleCourse()
        //{
        //    using var uow = CreateModificationUnitOfWork();

        //    // Sample course data
        //    var sampleCourse = new CourseUser(uow)
        //    {
        //        Category = "Diet",
        //        Picture = "course1.jpg",
        //        Rating = "4.2",
        //        Title = " Intro to Diet building",
        //        Price = "15.99",
        //        Author = "jaafar",
        //        Description = "this courses is an intro for every person who is intresed in building a healther body and have contrall more over his diet ",
        //        courseGoals = "how every food type functions in the body \n" +
        //        "how to sedual your snake timeing based in your goals ",
        //        level = "easy",
        //        duration = "2hours",
        //        lessons = "52",
        //        quizzes = "3",
        //        certifications = "yes",
        //        graduation = "300",
        //        SecurePayment = ""

        //    };

        //    // Commit changes to the database
        //    await uow.CommitChangesAsync();

        //    return sampleCourse;
        //}



    }


}