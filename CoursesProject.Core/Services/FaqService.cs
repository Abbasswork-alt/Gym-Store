using CoursesProject.Core.Data;
using DevExpress.Xpo;
namespace CoursesProject.Core.Services
{
    public class FaqService
    (IDataLayer dataLayer,
        UnitOfWork readUnitOfWork) : BaseService(dataLayer, readUnitOfWork)
    {
        public async Task<FAQUser> Get(UnitOfWork uow, int cid)
        {
            var query = uow.Query<FAQUser>().Where(x => x.Oid == cid);
            var faq = await query.FirstOrDefaultAsync();
            return faq;
        }

        public async Task<FAQUser> Add(string question , string answare )
        {
            var rnd = new Random();
            using var uow = CreateModificationUnitOfWork();
            var newevent = new FAQUser(uow)
            {
                question = question
                ,
                asnsware = answare
            };
            await uow.CommitChangesAsync();

            return newevent;

        }
        public async Task<FAQUser> Get(int cid)
        {
            var query = ReadUnitOfWork.Query<FAQUser>().Where(x => x.Oid == cid);
            var faq = await query.FirstOrDefaultAsync();
            return faq;
        }
        public async Task<List<FAQUser>> GetFAQ()
        {

            using var uow = CreateModificationUnitOfWork(); // Assuming this method creates a modification unit of work
            var faq1 = await uow.Query<FAQUser>().ToListAsync();
            return faq1;
        }
        public async Task DeleteFAQ(int oid)
        {
            var course = await Get(oid);
            await ReadUnitOfWork.DeleteAsync(course);
            await ReadUnitOfWork.CommitChangesAsync();
        }
    }
}
