using BookBorrow.Model.Requests;
using BookBorrow.Model.Responses;
using BookBorrow.Model.SearchObjects;

namespace BookBorrow.Services;

public interface IService<TModel, TSearch> where TSearch : BaseSearchObject
{
    Task<PagedResult<TModel>> GetAsync(TSearch search);
    Task<TModel> GetByIdAsync(int id);
}

public interface ICRUDService<TModel, TSearch, TInsert, TUpdate> : IService<TModel, TSearch> where TSearch : BaseSearchObject
{
    Task<TModel> CreateAsync(TInsert request);
    Task<TModel> UpdateAsync(int id, TUpdate request);
    Task DeleteAsync(int id);
}

public interface ICategoryService : ICRUDService<CategoryResponse, BaseSearchObject, CategoryUpsertRequest, CategoryUpsertRequest>;

public interface IAuthService
{
    Task<UserResponse> RegisterAsync(RegisterRequest request);
    Task<UserResponse> LoginAsync(LoginRequest request);
    Task<UserResponse> GetUserAsync(int userId);
    Task ChangePasswordAsync(int userId, ChangePasswordRequest request);
    Task<string?> CreatePasswordResetTokenAsync(string email);
    Task ResetPasswordAsync(ResetPasswordRequest request);
    Task RevokeTokenAsync(int userId, string jti, DateTime expiresAt);
    Task<bool> IsTokenValidAsync(int userId, string jti);
}
