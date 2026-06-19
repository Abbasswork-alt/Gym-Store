using System.Security.Claims;
using System.Text;
using CoursesProject.Core.Data;
using DevExpress.Xpo;

namespace CoursesProject.Core.Services;

public class StudentService(
    IDataLayer dataLayer,
    UnitOfWork readUnitOfWork) : BaseService(dataLayer, readUnitOfWork)
{

    public async Task<StudentUser> Get(string email)
    {
        var query = ReadUnitOfWork.Query<StudentUser>().Where(x => x.EmailAddress == email);
        return await query.FirstOrDefaultAsync();
    }
    public async Task<List<StudentUser>> GetAll()
    {
        // Assuming ReadUnitOfWork.Query<Orders>() returns IQueryable<Order>
        var query = ReadUnitOfWork.Query<StudentUser>();

        // Execute the query and return the result
        return await query.ToListAsync(); // Assuming you're using Entity Framework Core
    }
    public async Task DeleteUser(int oid)
    {
        var user = await Get(oid);
        await ReadUnitOfWork.DeleteAsync(user);
        await ReadUnitOfWork.CommitChangesAsync();
    }
    public async Task<List<StudentUser>> GetUsers()
    {
        using var uow = CreateModificationUnitOfWork(); // Assuming this method creates a modification unit of work
        var users = await uow.Query<StudentUser>().ToListAsync();
        return users;
    }
    public async Task<StudentUser> Get(int oid)
    {
        var query = ReadUnitOfWork.Query<StudentUser>().Where(x => x.Oid == oid);
        var user = await query.FirstOrDefaultAsync();
        return user;
    }
    public async Task<StudentUser> Get(UnitOfWork uow, int cid)
    {
        var query = uow.Query<StudentUser>().Where(x => x.Oid == cid);
        var user = await query.FirstOrDefaultAsync();
        return user;
    }



    public async Task<StudentUser> Add(string firstName, string lastName, string email, string password)
    {
        var rnd = new Random();
        using var uow = CreateModificationUnitOfWork();
        var newUser = new StudentUser(uow)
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
        var query = ReadUnitOfWork.Query<StudentUser>().Where(x => x.EmailAddress == email);
        var foundUser = await query.FirstOrDefaultAsync();
        
        if (foundUser is null) return false;
        
        return PasswordService.ValidateHash(foundUser.Password, password);

    }
    
    public async Task MarkEmailAsConfirmed(int oid)
    {
        using var uow = CreateModificationUnitOfWork();
        var query = uow.Query<StudentUser>().Where(x => x.Oid == oid);
        var foundUser = await query.FirstAsync();
        foundUser.IsEmailConfirmed = true;
        foundUser.EmailConfirmedDateTime = DateTime.Now;
        foundUser.Save();
        await uow.CommitChangesAsync();
    }

    public async Task EditProfile(int oid,string fname, string lname, string email, string? password,string cc)
    {
        using var uow = CreateModificationUnitOfWork();
        var query = uow.Query<StudentUser>().Where(x => x.Oid == oid);
        var foundUser = await query.FirstAsync();
        foundUser.FirstName = fname;
        foundUser.LastName = lname;
        foundUser.EmailAddress = email;
        if (string.IsNullOrWhiteSpace(password)==false )
        {
            foundUser.Password = PasswordService.HashPassword(password);
        }

        foundUser.CreditCardCredentials = cc;
        foundUser.Save();
        await uow.CommitChangesAsync();
    }

    public async Task<string?> ResetPassword(string email)
    {
        using var uow = CreateModificationUnitOfWork();
        var query = uow.Query<StudentUser>().Where(x => x.EmailAddress == email);
        var foundUser = await query.FirstOrDefaultAsync();
        if (foundUser is not null)
        {
            var newPassword = GeneratePassword(8);
            foundUser.Password =PasswordService.HashPassword(newPassword);
            foundUser.Save();
            await uow.CommitChangesAsync();
            return newPassword;
        }

        return null;
    }
    
    static string GeneratePassword(int length)
    {
        const string validChars = "ABCDEFGHJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789!@#$%^&*?_";
        StringBuilder password = new StringBuilder();
        Random random = new Random();

        for (int i = 0; i < length; i++)
        {
            password.Append(validChars[random.Next(validChars.Length)]);
        }

        return password.ToString();
    }
}