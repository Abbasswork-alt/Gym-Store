using CoursesProject.Core.Data;
using DevExpress.Xpo;
namespace CoursesProject.Core.Services
{
    public class TrackWorkOuts
    (IDataLayer dataLayer,
        UnitOfWork readUnitOfWork) : BaseService(dataLayer, readUnitOfWork)
    {
        public async Task<TrackWorkOut> Get(UnitOfWork uow, int cid)
        {
            var query = uow.Query<TrackWorkOut>().Where(x => x.Oid == cid);
            var WQ = await query.FirstOrDefaultAsync();
            return WQ;
        }

        public async Task<TrackWorkOut> Add(string muscleGroup, int sets, int reps, int userId,double weight)
        {
            var rnd = new Random();
            using var uow = CreateModificationUnitOfWork();
            var newwq = new TrackWorkOut(uow)
            {
                MuscleGroup = muscleGroup,
                Reps = reps,
                Sets = sets,
                Date = DateTime.Now,
                UserID = userId,
                Weights= weight,
            };
            await uow.CommitChangesAsync();

            return newwq;

        }
        public async Task<TrackWorkOut> Get(int cid)
        {
            var query = ReadUnitOfWork.Query<TrackWorkOut>().Where(x => x.Oid == cid);
            var w = await query.FirstOrDefaultAsync();
            return w;
        }
        public async Task DeleteWQ(int oid)
        {
            var wq = await Get(oid);
            await ReadUnitOfWork.DeleteAsync(wq);
            await ReadUnitOfWork.CommitChangesAsync();
        }
        public async Task<List<TrackWorkOut>> GetWorkOuts(int userId)
        {
            using var uow = CreateModificationUnitOfWork(); // Assuming this method creates a modification unit of work
            var Wrkout = await uow.Query<TrackWorkOut>().Where(x => x.UserID == userId).ToListAsync();
            return Wrkout;
        }
    }
}
