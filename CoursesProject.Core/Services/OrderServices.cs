using System.Security.Claims;
using CoursesProject.Core.Data;
using DevExpress.Xpo;

namespace CoursesProject.Core.Services;

public class OrderServices(

    IDataLayer dataLayer,
    UnitOfWork readUnitOfWork) : BaseService(dataLayer, readUnitOfWork)
{

    public async Task<Orders> Get(int orderId)
    {
        var query = ReadUnitOfWork.Query<Orders>().Where(x => x.Oid == orderId);
        return await query.FirstOrDefaultAsync();
    }
    public async Task<List<Orders>> GetAll()
    {
        // Assuming ReadUnitOfWork.Query<Orders>() returns IQueryable<Order>
        var query = ReadUnitOfWork.Query<Orders>();

        // Execute the query and return the result
        return await query.ToListAsync(); // Assuming you're using Entity Framework Core
    }
    public async Task<double[]> GetAlls()
    {
        // Assuming ReadUnitOfWork.Query<Orders>() returns IQueryable<Order>
        var query = ReadUnitOfWork.Query<Orders>();

        // Execute the query, select the TotalAmount property, and return the result as an array of doubles
        return await query.Select(order => (double)order.Price).ToArrayAsync();
    }
    public async Task<string[]> GetAlldates()
    {
        // Assuming ReadUnitOfWork.Query<Orders>() returns IQueryable<Order>
        var query = ReadUnitOfWork.Query<Orders>();

        // Execute the query, select the TotalAmount property, and return the result as an array of doubles
        return await query.Select(order => order.DateAdded.ToString()).ToArrayAsync();
    }

    public async Task<Orders> CreateOrder(int userId, int courseId, decimal price )
    {
        using var uow = CreateModificationUnitOfWork();
        var order = new Orders(uow)
        {
            UserId = userId,
            Price = price,
            DateAdded = DateTime.Now,
            CourseId = courseId,
            IsPaid = false,
            PaidDate = null
        };
        await uow.CommitChangesAsync();
        return order;
    }

    public async Task MarkOrderAsPaid(int orderId)
    {
        var order = await Get(orderId);
        order.IsPaid = true;
        order.PaidDate = DateTime.Now;
        order.Save();
        await ReadUnitOfWork.CommitChangesAsync();
    }

    public async Task DeleteOrder(int oid)
    {
        var user = await Get(oid);
        await ReadUnitOfWork.DeleteAsync(user);
        await ReadUnitOfWork.CommitChangesAsync();
    }

    //public async Task<StudentUser> Get(int oid)
    //{
    //    var query = ReadUnitOfWork.Query<StudentUser>().Where(x => x.Oid == oid);
    //    var user = await query.FirstOrDefaultAsync();
    //    return user;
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

    //public async Task<StudentUser> Add(string firstName, string lastName, string email, string password)
    //{
    //    var rnd = new Random();
    //    using var uow = CreateModificationUnitOfWork();
    //    var newUser = new StudentUser(uow)
    //    {
    //        FirstName = firstName,
    //        LastName = lastName,
    //        EmailAddress = email,
    //        Password = password,
    //        DateAdded = DateTime.Now,
    //        ConfirmationCode = rnd.Next(83758, 999999).ToString(),
    //        IsEmailConfirmed = false
    //    };
    //    await uow.CommitChangesAsync();

    //    return newUser;
    //}

    //public async Task<bool> IsCredentialsValid(string email, string password)
    //{
    //    var query = ReadUnitOfWork.Query<StudentUser>().Where(x => x.EmailAddress == email && x.Password == password);
    //    var foundUser = await query.FirstOrDefaultAsync();
    //    return foundUser is not null;
    //}

    //public async Task MarkEmailAsConfirmed(int oid)
    //{
    //    using var uow = CreateModificationUnitOfWork();
    //    var query = uow.Query<StudentUser>().Where(x => x.Oid == oid);
    //    var foundUser = await query.FirstAsync();
    //    foundUser.IsEmailConfirmed = true;
    //    foundUser.EmailConfirmedDateTime = DateTime.Now;
    //    foundUser.Save();
    //    await uow.CommitChangesAsync();
    //}

    //public async Task EditProfile(int oid, string fname, string lname, string email, string password)
    //{
    //    using var uow = CreateModificationUnitOfWork();
    //    var query = uow.Query<StudentUser>().Where(x => x.Oid == oid);
    //    var foundUser = await query.FirstAsync();
    //    foundUser.FirstName = fname;
    //    foundUser.LastName = lname;
    //    foundUser.EmailAddress = email;
    //    foundUser.Password = password;
    //    foundUser.Save();
    //    await uow.CommitChangesAsync();
    //}

}