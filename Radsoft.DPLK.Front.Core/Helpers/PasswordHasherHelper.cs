using System.Security.Cryptography;

namespace Radsoft.DPLK.Front.Core.Helpers;

public interface IPasswordHasherHelper
{
    string Hash(string password);
    bool Verify(string password, string passwordHash);
}

public class PasswordHasherHelper : IPasswordHasherHelper
{
    private const int SaltSize = 16;
    private const int HashSize = 32;
    private const int Iterations = 10000;

    private static readonly HashAlgorithmName Algorithm = HashAlgorithmName.SHA512;

    public string Hash(string password)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, Algorithm, HashSize);
        string idRng = Guid.NewGuid().ToString().Replace("-", "");
        return $"{Convert.ToHexString(hash)}-{Convert.ToHexString(salt)}-{idRng}";
    }

    public bool Verify(string password, string passwordHash)
    {
        string[] split = passwordHash.Split('-');
        byte[] hash = Convert.FromHexString(split[0]);
        byte[] salt = Convert.FromHexString(split[1]);
        byte[] newHash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, Algorithm, HashSize);
        return CryptographicOperations.FixedTimeEquals(hash, newHash);
    }
}
