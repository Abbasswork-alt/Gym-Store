using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.ComponentModel;
using System.Reflection.Emit;
using System.Security.Claims;
using CoursesProject.Core.Data;
using DevExpress.Xpo;
using DevExpress.Xpo.DB;
using CoursesProject.Core.Services;
namespace CoursesProject.Core.Services
{

    public class EventServices(
               IDataLayer dataLayer,
               UnitOfWork readUnitOfWork) : BaseService(dataLayer, readUnitOfWork)
    {

        public async Task<EventUser> Get(string Category)
        {
            var query = ReadUnitOfWork.Query<EventUser>().Where(x => x.Category == Category);
            return await query.FirstOrDefaultAsync();
        }

        public async Task<EventUser> Get(int cid)
        {
            var query = ReadUnitOfWork.Query<EventUser>().Where(x => x.Oid == cid);
            var Event = await query.FirstOrDefaultAsync();
            return Event;
        }
        public async Task<EventUser> Get(UnitOfWork uow, int cid)
        {
            var query = uow.Query<EventUser>().Where(x => x.Oid == cid);
            var eventt = await query.FirstOrDefaultAsync();
            return eventt;
        }

        public async Task<EventUser> Add(string Title, string author, string date, string location, string price, string Category,  string decription, string courseGoals, string startupTime, string duration, string lessons, string quizzes, string certifications, string graduation, string SecurePayment, string googlemap)
        {
            var rnd = new Random();
            using var uow = CreateModificationUnitOfWork();
            var newevent = new EventUser(uow)
            {
                location = location,
                Category = Category,
                date = date,
                Title = Title,
                Price = price,
                Author = author,
                Description = decription,
                courseGoals = courseGoals,
                startupTime = startupTime,
                duration = duration,
                lessons = lessons,
                quizzes = quizzes,
                certifications = certifications,
                graduation = graduation,
                SecurePayment = SecurePayment,
                googlemap = googlemap
            };


            await uow.CommitChangesAsync();

            return newevent;

        }

        public async Task<EventUser> AddSampleEvent()
        {
            using var uow = CreateModificationUnitOfWork();

            // Sample event data
            var sampleEvent = new EventUser(uow)
            {
                Title = "Sample Event",
                Author = "abbass ",
                date = "25 June, 2024",
                location = "United Kingdom",
                Price = "Free",
                Category = "Fitness",
                Description = "This is a sample event description.",
                courseGoals = "Learn about the event topics and how to achieve your goals.",
                startupTime = "10:00 AM",
                duration = "3 hours",
                lessons = "5",
                quizzes = "2",
                certifications = "Yes",
                graduation = "Certificate of Completion",
                SecurePayment = "Not Required"
            };

            await uow.CommitChangesAsync();

            return sampleEvent;
        }


        public async Task<EventUser?> GetEvent(int eventId)
        {
            using var uow = CreateModificationUnitOfWork(); // Ensure this returns a DbContext or equivalent
            var query = uow.Query<EventUser>().Where(e => e.Oid == eventId);
            var events = await query.FirstOrDefaultAsync();
            return events;
        }


        public async Task<List<EventUser>> GetEvent()
        {

            using var uow = CreateModificationUnitOfWork(); // Assuming this method creates a modification unit of work
            var events = await uow.Query<EventUser>().ToListAsync();
            return events;
        }

        public async Task DeleteEvent(int oid)
        {
            var eventt = await Get(oid);
            await ReadUnitOfWork.DeleteAsync(eventt);
            await ReadUnitOfWork.CommitChangesAsync();
        }
    }

}