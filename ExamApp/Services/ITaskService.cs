using ExamApp.Models;

namespace ExamApp.Services
{
    public interface ITaskService
    {
        Task<(bool IsValid, List<string> Errors)> CreateAsync(TaskItem task);
        Task<(bool IsValid, List<string> Errors)> UpdateAsync(TaskItem task);
        Task<List<TaskItem>> GetAllSortedAsync(string? sortBy, string? sortOrder);
        Task<TaskItem?> GetByIdAsync(int id);
    }
}
