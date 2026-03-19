using ExamApp.DAL.Repositories.Abstract;
using ExamApp.Models;

namespace ExamApp.Services
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _repository;

        public TaskService(ITaskRepository repository)
        {
            _repository = repository;
        }

        public async Task<(bool IsValid, List<string> Errors)> CreateAsync(TaskItem task)
        {
            var errors = Validate(task);

            if (errors.Any())
                return (false, errors);

            await _repository.AddAsync(task);
            await _repository.SaveChangesAsync();

            return (true, new List<string>());
        }

        public async Task<(bool IsValid, List<string> Errors)> UpdateAsync(TaskItem task)
        {
            var errors = Validate(task);

            if (errors.Any())
                return (false, errors);

            await _repository.UpdateAsync(task);
            await _repository.SaveChangesAsync();

            return (true, new List<string>());
        }

        public async Task<TaskItem?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<List<TaskItem>> GetAllSortedAsync(string? sortBy, string? sortOrder)
        {
            var tasks = await _repository.GetAllAsync();

            bool desc = sortOrder?.ToLower() == "desc";

            tasks = sortBy?.ToLower() switch
            {
                "priority" => desc
                    ? tasks.OrderByDescending(t => t.Priority).ToList()
                    : tasks.OrderBy(t => t.Priority).ToList(),

                "deadline" => desc
                    ? tasks.OrderByDescending(t => t.Deadline).ToList()
                    : tasks.OrderBy(t => t.Deadline).ToList(),

                _ => tasks.OrderBy(t => t.Id).ToList()
            };

            return tasks;
        }

        private List<string> Validate(TaskItem task)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(task.Title))
                errors.Add("Title boş ola bilməz.");

            if (task.Deadline.HasValue && task.Deadline.Value < DateTime.Now)
                errors.Add("Deadline keçmiş tarix ola bilməz.");

            return errors;
        }
    }

}
