using CoursesProject.Core.Services;
using Microsoft.AspNetCore.Mvc;

namespace CoursesProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VideoController(CourseService courseService) : Controller
    {
        public CourseService CourseService { get; } = courseService;

        [HttpGet("{courseId}")]
        public async Task<FileStreamResult> GetVideo(int courseId)
        {
            var course = await CourseService.GetCourse(courseId);
            var file = System.IO.File.ReadAllBytes(course.VideoPhysicalPath);
            var ms = new MemoryStream(file);
            return new FileStreamResult(ms, "application/video");
        }
    }
}
