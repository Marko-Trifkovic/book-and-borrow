using System.Security.Cryptography;
using System.Text;
using BookBorrow.Model.Exceptions;
using BookBorrow.Model.Requests;
using BookBorrow.Model.Responses;
using BookBorrow.Services.Database;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;

namespace BookBorrow.Services;

public class AuthService(BookBorrowDbContext database, IMapper mapper) : IAuthService
{
    public async Task<UserResponse> RegisterAsync(RegisterRequest request)
    {
        if (await database.Users.AnyAsync(user => user.Username == request.Username))
        {
            throw new BusinessException("Korisničko ime je već zauzeto.");
        }
        if (await database.Users.AnyAsync(user => user.Email == request.Email))
        {
            throw new BusinessException("Korisnik sa ovom e-mail adresom već postoji.");
        }
        if (!await database.Cities.AnyAsync(city => city.Id == request.CityId))
        {
            throw new BusinessException("Odabrani grad ne postoji.");
        }

        var memberRole = await database.Roles.SingleAsync(role => role.Name == "Member");
        var user = new User
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            Username = request.Username,
            Email = request.Email,
            PhoneNumber = request.PhoneNumber,
            CityId = request.CityId,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UserRoles = [new UserRole { Role = memberRole }],
        };
        database.Users.Add(user);
        await database.SaveChangesAsync();

        return await GetUserAsync(user.Id);
    }

    public async Task<UserResponse> LoginAsync(LoginRequest request)
    {
        var user = await database.Users.AsNoTracking().FirstOrDefaultAsync(user => user.Username == request.Username);
        if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
        {
            throw new BusinessException("Pogrešno korisničko ime ili lozinka.");
        }
        if (!user.IsActive)
        {
            throw new BusinessException("Korisnički račun je deaktiviran. Obratite se biblioteci.");
        }

        return await GetUserAsync(user.Id);
    }

    public async Task<UserResponse> GetUserAsync(int userId)
    {
        var user = await database.Users
            .AsNoTracking()
            .Include(user => user.City)
            .Include(user => user.UserRoles).ThenInclude(userRole => userRole.Role)
            .FirstOrDefaultAsync(user => user.Id == userId)
            ?? throw new NotFoundException("Korisnik ne postoji.");

        var response = mapper.Map<UserResponse>(user);
        response.Roles = user.UserRoles.Select(userRole => userRole.Role.Name).ToList();
        return response;
    }

    public async Task ChangePasswordAsync(int userId, ChangePasswordRequest request)
    {
        var user = await database.Users.FindAsync(userId) ?? throw new NotFoundException("Korisnik ne postoji.");
        if (!BCrypt.Net.BCrypt.Verify(request.CurrentPassword, user.PasswordHash))
        {
            throw new BusinessException("Trenutna lozinka nije ispravna.");
        }

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
        await database.SaveChangesAsync();
    }

    public async Task<string?> CreatePasswordResetTokenAsync(string email)
    {
        var user = await database.Users.FirstOrDefaultAsync(user => user.Email == email && user.IsActive);
        if (user == null)
        {
            return null;
        }

        var token = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
        database.PasswordResetTokens.Add(new PasswordResetToken
        {
            UserId = user.Id,
            TokenHash = HashToken(token),
            ExpiresAt = DateTime.UtcNow.AddHours(1),
        });
        await database.SaveChangesAsync();
        return token;
    }

    public async Task ResetPasswordAsync(ResetPasswordRequest request)
    {
        var tokenHash = HashToken(request.Token);
        var resetToken = await database.PasswordResetTokens
            .Include(resetToken => resetToken.User)
            .FirstOrDefaultAsync(resetToken => resetToken.TokenHash == tokenHash && resetToken.UsedAt == null && resetToken.ExpiresAt > DateTime.UtcNow)
            ?? throw new BusinessException("Kod za reset lozinke je nevažeći ili je istekao.");

        resetToken.UsedAt = DateTime.UtcNow;
        resetToken.User.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
        await database.SaveChangesAsync();
    }

    public async Task RevokeTokenAsync(int userId, string jti, DateTime expiresAt)
    {
        if (await database.RevokedTokens.AnyAsync(revokedToken => revokedToken.Jti == jti))
        {
            return;
        }

        database.RevokedTokens.Add(new RevokedToken { UserId = userId, Jti = jti, ExpiresAt = expiresAt });
        await database.SaveChangesAsync();
    }

    public async Task<bool> IsTokenValidAsync(int userId, string jti)
    {
        return !await database.RevokedTokens.AnyAsync(revokedToken => revokedToken.Jti == jti)
            && await database.Users.AnyAsync(user => user.Id == userId && user.IsActive);
    }

    private static string HashToken(string token) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
}
