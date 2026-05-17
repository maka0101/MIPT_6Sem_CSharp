using TaskHub.Models;
using TaskHub.Repositories;

namespace TaskHub.Services;

public class TaskService
{
    private readonly Repository<TaskItem> _repository = new();
    private int _nextId = 1;

    public void AddTask(
        string title,
        string description,
        TaskPriority priority,
        DateTime deadline,
        TaskState status)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Название задачи не может быть пустым.");

        var task = new TaskItem
        {
            Id = _nextId++,
            Title = title,
            Description = description,
            Priority = priority,
            Deadline = deadline,
            Status = status
        };

        _repository.Add(task);
    }

    public List<TaskItem> GetAllTasks()
    {
        return _repository.GetAll();
    }

    public TaskItem? GetById(int id)
    {
        return _repository.GetAll().FirstOrDefault(t => t.Id == id);
    }

    public bool DeleteTask(int id)
    {
        var task = GetById(id);

        if (task == null)
            return false;

        return _repository.Remove(task);
    }

    public bool EditTask(
        int id,
        string? title,
        string? description,
        TaskPriority? priority,
        TaskState? status)
    {
        var task = GetById(id);

        if (task == null)
            return false;

        if (!string.IsNullOrWhiteSpace(title))
            task.Title = title;

        if (!string.IsNullOrWhiteSpace(description))
            task.Description = description;

        if (priority.HasValue)
            task.Priority = priority.Value;

        if (status.HasValue)
            task.Status = status.Value;

        return true;
    }

    public List<TaskItem> GetDoneTasks()
    {
        return _repository.Find(t => t.Status == TaskState.Done);
    }

    public List<TaskItem> GetNotDoneTasks()
    {
        return _repository.Find(t => t.Status != TaskState.Done);
    }

    public List<TaskItem> GetHighPriorityTasks()
    {
        return _repository.Find(t => t.Priority == TaskPriority.High);
    }

    public List<TaskItem> SearchByTitle(string title)
    {
        return _repository.Find(t =>
            t.Title.Contains(title, StringComparison.OrdinalIgnoreCase));
    }

    public List<TaskItem> SearchByStatus(TaskState status)
    {
        return _repository.Find(t => t.Status == status);
    }

    public List<TaskItem> SearchByPriority(TaskPriority priority)
    {
        return _repository.Find(t => t.Priority == priority);
    }

    public Dictionary<TaskPriority, int> GetPriorityStatistics()
    {
        return _repository.GetAll()
            .GroupBy(t => t.Priority)
            .ToDictionary(g => g.Key, g => g.Count());
    }

    public void ReplaceAll(List<TaskItem> tasks)
    {
        _repository.Clear();

        foreach (var task in tasks)
            _repository.Add(task);

        _nextId = tasks.Count == 0 ? 1 : tasks.Max(t => t.Id) + 1;
    }
}