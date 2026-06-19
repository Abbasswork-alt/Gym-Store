using System.Security.Cryptography;
using System.Text;
using Isopoh.Cryptography.Argon2;

namespace CoursesProject.Core.Services;

public static class PasswordService
{
       private static readonly RandomNumberGenerator Rng = RandomNumberGenerator.Create();
    public static string HashPassword(string password)
    {
        var passwordBytes = Encoding.UTF8.GetBytes(password);
        var salt = new byte[16];
        //var secret = Convert.FromBase64String(secret64);
        // somewhere in the class definition:
        //   
        //   
        Rng.GetBytes(salt);

        var config = new Argon2Config
        {
            Type = Argon2Type.DataIndependentAddressing,
            Version = Argon2Version.Nineteen,
            TimeCost = 10,
            MemoryCost = 32768,
            Lanes = 5,
            Threads = Environment.ProcessorCount, // higher than "Lanes" doesn't help (or hurt)
            Password = passwordBytes,
            Salt = salt, // >= 8 bytes if not null
            //Secret = secret, // from somewhere
            //AssociatedData = associatedData, // from somewhere
            HashLength = 20 // >= 4
        };
        var argon2A = new Argon2(config);
        string hashString;
        using var hashA = argon2A.Hash();
        hashString = config.EncodeString(hashA.Buffer);

        return hashString;
    }

    public static bool ValidateHash(string hashString, string password)
    {
        //var secret = Convert.FromBase64String(secret64);
        var passwordBytes = Encoding.UTF8.GetBytes(password);
        return Argon2.Verify(hashString, passwordBytes, null, 5);
    }
}