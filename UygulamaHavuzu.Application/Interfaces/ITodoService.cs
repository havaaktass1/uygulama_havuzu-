using UygulamaHavuzu.Domain.Entities;

namespace UygulamaHavuzu.Application.Interfaces
{
    public interface ITodoService
    {
        Task<List<Todo>> GetAllAsync(int userId);
        Task<Todo?> GetByIdAsync(int id);
        Task AddAsync(Todo todo);
        Task UpdateAsync(Todo todo);
        Task DeleteAsync(int id);
    }
}