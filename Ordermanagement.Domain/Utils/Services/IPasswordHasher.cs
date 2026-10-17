namespace BabyShop.Domain.Utils.Services;

public interface IPasswordHasher
{
    /// <summary>
    /// Hashes a password for storage
    /// </summary>
    /// <param name="password">Plain password</param>
    /// <returns>Hash to store in the database</returns>
    string Hash(string password);

    /// <summary>
    /// Checks a password against a stored hash
    /// </summary>
    /// <param name="password">Plain password</param>
    /// <param name="hash">Stored hash</param>
    bool Verify(string password, string hash);
}
