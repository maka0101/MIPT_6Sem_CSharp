namespace TaskHub.Services;

public class DeadlineMonitor
{
    private readonly TaskService _taskService;
    private CancellationTokenSource? _cts;

    public DeadlineMonitor(TaskService taskService)
    {
        _taskService = taskService;
    }

    public void Start()
    {
        _cts = new CancellationTokenSource();

        Task.Run(async () =>
        {
            while (!_cts.Token.IsCancellationRequested)
            {
                CheckDeadlines();

                await Task.Delay(5000, _cts.Token);
            }
        }, _cts.Token);
    }

    private void CheckDeadlines()
    {
        var overdueTasks = _taskService
            .GetAllTasks()
            .Where(t => t.IsOverdue())
            .ToList();

        if (overdueTasks.Count == 0)
            return;

        Console.WriteLine("\n[Уведомление] Есть просроченные задачи:");

        foreach (var task in overdueTasks)
        {
            Console.WriteLine($"- [{task.Id}] {task.Title}, дедлайн: {task.Deadline:dd.MM.yyyy HH:mm}");
        }

        Console.WriteLine();
    }

    public void Stop()
    {
        _cts?.Cancel();
    }
}