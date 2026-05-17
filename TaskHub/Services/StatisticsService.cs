using TaskHub.Models;

namespace TaskHub.Services;

public static class StatisticsService
{
    public static void PrintStatistics(TaskService taskService)
    {
        var tasks = taskService.GetAllTasks();

        int total = tasks.Count;
        int done = tasks.Count(t => t.Status == TaskState.Done);
        int overdue = tasks.Count(t => t.IsOverdue());

        Console.WriteLine("\n=== Статистика ===");
        Console.WriteLine($"Всего задач: {total}");
        Console.WriteLine($"Выполнено: {done}");
        Console.WriteLine($"Просрочено: {overdue}");

        Console.WriteLine("\nПо приоритетам:");

        var priorityStats = taskService.GetPriorityStatistics();

        foreach (TaskPriority priority in Enum.GetValues<TaskPriority>())
        {
            int count = priorityStats.ContainsKey(priority)
                ? priorityStats[priority]
                : 0;

            Console.WriteLine($"{priority}: {count}");
        }
    }
}