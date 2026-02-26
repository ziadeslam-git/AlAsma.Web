using AlAsma.Web.Interfaces;
using AlAsma.Web.Models;

namespace AlAsma.Web.Services;

public class AuthService(IUnitOfWork uow) : IAuthService
{
    private readonly IUnitOfWork _uow = uow;

    public async Task<Author?> ValidateAsync(string code, string password)
    {
        var author = await _uow.Authors.GetByCodeAsync(code);
        if (author is null) return null;

        return BCrypt.Net.BCrypt.Verify(password, author.PasswordHash) ? author : null;
    }
}