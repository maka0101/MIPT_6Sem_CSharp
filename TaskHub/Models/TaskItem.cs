namespace TaskHub.Models;

public class TaskItem
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public TaskPriority Priority { get; set; }

    public DateTime Deadline { get; set; }

    public TaskState Status { get; set; }

    public bool IsOverdue()
    {
        return Status != TaskState.Done && Deadline < DateTime.Now;
    }

    public override string ToString()
    {
        string overdueText = IsOverdue() ? " | ПРОСРОЧЕНА" : "";

        return $"[{Id}] {Title}\n" +
               $"Описание: {Description}\n" +
               $"Приоритет: {Priority}\n" +
               $"Дедлайн: {Deadline:dd.MM.yyyy HH:mm}\n" +
               $"Статус: {Status}{overdueText}\n";
    }
}