using System.ComponentModel.DataAnnotations.Schema;

namespace ExamApp.Models
{
    public class TaskItem
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        public PriorityLevel Priority { get; set; }

        public DateTime? Deadline { get; set; }
        public bool IsCompleted { get; set; }

        [NotMapped]
        public TaskStatus Status
        {
            get
            {
                if (IsCompleted)
                    return TaskStatus.Done;

                if (Deadline.HasValue)
                {
                    if (Deadline.Value < DateTime.Now)
                        return TaskStatus.Overdue;

                    if (Deadline.Value <= DateTime.Now.AddHours(24))
                        return TaskStatus.Urgent;
                }

                return TaskStatus.Active;
            }
        }
    }
}
