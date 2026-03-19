using ExamApp.Models;

namespace ExamApp.DAL.Repositories.Abstract
{
    public interface ITaskRepository
    {
        Task<List<TaskItem>> GetAllAsync();
        Task<TaskItem?> GetByIdAsync(int id);
        Task AddAsync(TaskItem task);
        Task UpdateAsync(TaskItem task);
        Task SaveChangesAsync();
    }
}
