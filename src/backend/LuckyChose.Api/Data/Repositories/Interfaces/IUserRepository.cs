using LuckyChose.Api.Models.Entities;

namespace LuckyChose.Api.Data.Repositories.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(long id);
    Task<User?> GetByUsernameAsync(string username);
    Task<User> CreateAsync(User user);
    Task UpdateAsync(User user);
    Task<int> GetTotalCountAsync();
    Task<int> GetTodayRegisterCountAsync();
    Task<List<User>> GetAllAsync(int page, int size);
}
