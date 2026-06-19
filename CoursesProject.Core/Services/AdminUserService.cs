using CoursesProject.Core.Data;
using DevExpress.Xpo;

namespace CoursesProject.Core.Services;

public class AdminUserService(
    IDataLayer dataLayer,
    UnitOfWork readUnitOfWork) : BaseService(dataLayer, readUnitOfWork)
{
    public async Task<AdminUser> Get(string email)
    {
        var query = ReadUnitOfWork.Query<AdminUser>().Where(x => x.EmailAddress == email);
        return await query.FirstOrDefaultAsync();
    }

    public async Task<List<AdminUser>> GetAll()
    {
        // Assuming ReadUnitOfWork.Query<Orders>() returns IQueryable<Order>
        var query = ReadUnitOfWork.Query<AdminUser>();

        // Execute the query and return the result
        return await query.ToListAsync(); // Assuming you're using Entity Framework Core
    }

    public async Task DeleteUser(int oid)
    {
        var user = await Get(oid);
        await ReadUnitOfWork.DeleteAsync(user);
        await ReadUnitOfWork.CommitChangesAsync();
    }

    public async Task<List<AdminUser>> GetUsers()
    {
        using var uow = CreateModificationUnitOfWork(); // Assuming this method creates a modification unit of work
        var users = await uow.Query<AdminUser>().ToListAsync();
        return users;
    }

    public async Task<AdminUser> Get(int oid)
    {
        var query = ReadUnitOfWork.Query<AdminUser>().Where(x => x.Oid == oid);
        var user = await query.FirstOrDefaultAsync();
        return user;
    }

    public async Task<AdminUser> Get(UnitOfWork uow, int cid)
    {
        var query = uow.Query<AdminUser>().Where(x => x.Oid == cid);
        var user = await query.FirstOrDefaultAsync();
        return user;
    }


    public async Task<AdminUser> Add(string firstName, string lastName, string email, string password)
    {
        var rnd = new Random();
        using var uow = CreateModificationUnitOfWork();
        var newUser = new AdminUser(uow)
        {
            FirstName = firstName,
            LastName = lastName,
            EmailAddress = email,
            Password = PasswordService.HashPassword(password),
            DateAdded = DateTime.Now,
            ConfirmationCode = rnd.Next(83758, 999999).ToString(),
            IsEmailConfirmed = false
        };
        await uow.CommitChangesAsync();

        return newUser;
    }

    public async Task<bool> IsCredentialsValid(string email, string password)
    {
        var query = ReadUnitOfWork.Query<AdminUser>().Where(x => x.EmailAddress == email);
        var foundUser = await query.FirstOrDefaultAsync();

        if (foundUser is null) return false;

        return PasswordService.ValidateHash(foundUser.Password, password);
    }

    public async Task MarkEmailAsConfirmed(int oid)
    {
        using var uow = CreateModificationUnitOfWork();
        var query = uow.Query<AdminUser>().Where(x => x.Oid == oid);
        var foundUser = await query.FirstAsync();
        foundUser.IsEmailConfirmed = true;
        foundUser.EmailConfirmedDateTime = DateTime.Now;
        foundUser.Save();
        await uow.CommitChangesAsync();
    }

    public async Task EditProfile(int oid, string fname, string lname, string email, string password, string cc)
    {
        using var uow = CreateModificationUnitOfWork();
        var query = uow.Query<AdminUser>().Where(x => x.Oid == oid);
        var foundUser = await query.FirstAsync();
        foundUser.FirstName = fname;
        foundUser.LastName = lname;
        foundUser.EmailAddress = email;
        foundUser.Password = PasswordService.HashPassword(password);
        foundUser.CreditCardCredentials = cc;
        foundUser.Save();
        await uow.CommitChangesAsync();
    }
}