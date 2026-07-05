using BookingOderApi.Application.Interfaces;

namespace BookingOderApi.Infrastructure.Security;

public class BcryptPasswordHasher : IPasswordHasher
{
    public string Hash(string password)
    {
        return PasswordHasher.Hash(password);
    }

    public bool Verify(string password, string hash)
    {
        return PasswordHasher.Verify(password, hash);
    }
}
