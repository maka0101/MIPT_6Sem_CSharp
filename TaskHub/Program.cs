using TaskHub.Models;
using TaskHub.Services;
using TaskHub.Utils;

namespace TaskHub;

public class Program
{
    private const string FilePath = "tasks.json";

    public static async Task Main()
    {
        var taskService = new TaskService();

        using var fileStorage = new FileStorage(FilePath);

        var loadedTasks = await fileStorage.LoadAsync();
        taskService.ReplaceAll(loadedTasks);

        var monitor = new DeadlineMonitor(taskService);
        monitor.Start();

        bool running = true;

        while (running)
        {
            PrintMenu();

            int choice = ConsoleHelper.ReadInt("Выберите пункт: ");

            try
            {
                switch (choice)
                {
                    case 1:
                        CreateTask(taskService);
                        break;

                    case 2:
                        ShowTasks(taskService);
                        break;

                    case 3:
                        EditTask(taskService);
                        break;

                    case 4:
                        DeleteTask(taskService);
                        break;

                    case 5:
                        SearchTasks(taskService);
                        break;

                    case 6:
                        StatisticsService.PrintStatistics(taskService);
                        break;

                    case 7:
                        await fileStorage.SaveAsync(taskService.GetAllTasks());
                        Console.WriteLine("Задачи сохранены.");
                        break;

                    case 8:
                        var tasks = await fileStorage.LoadAsync();
                        taskService.ReplaceAll(tasks);
                        Console.WriteLine("Задачи загружены.");
                        break;

                    case 0:
                        await fileStorage.SaveAsync(taskService.GetAllTasks());
                        monitor.Stop();
                        running = false;
                        Console.WriteLine("Выход из приложения.");
                        break;

                    default:
                        Console.WriteLine("Такого пункта меню нет.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }
    }

    private static void PrintMenu()
    {
        Console.WriteLine("\n===== TaskHub =====");
        Console.WriteLine("1. Создать задачу");
        Console.WriteLine("2. Просмотреть задачи");
        Console.WriteLine("3. Редактировать задачу");
        Console.WriteLine("4. Удалить задачу");
        Console.WriteLine("5. Поиск задач");
        Console.WriteLine("6. Статистика");
        Console.WriteLine("7. Сохранить задачи в файл");
        Console.WriteLine("8. Загрузить задачи из файла");
        Console.WriteLine("0. Выход");
    }

    private static void CreateTask(TaskService taskService)
    {
        string title = ConsoleHelper.ReadString("Название: ");
        string description = ConsoleHelper.ReadString("Описание: ");

        TaskPriority priority = ConsoleHelper.ReadPriority();

        DateTime deadline = ConsoleHelper.ReadDateTime("Дедлайн, например 20.05.2026 18:30: ");

        TaskState status = ConsoleHelper.ReadStatus();

        taskService.AddTask(title, description, priority, deadline, status);

        Console.WriteLine("Задача создана.");
    }

    private static void ShowTasks(TaskService taskService)
    {
        Console.WriteLine("\n1. Все задачи");
        Console.WriteLine("2. Выполненные");
        Console.WriteLine("3. Невыполненные");
        Console.WriteLine("4. Высокий приоритет");

        int choice = ConsoleHelper.ReadInt("Ваш выбор: ");

        List<TaskItem> tasks = choice switch
        {
            1 => taskService.GetAllTasks(),
            2 => taskService.GetDoneTasks(),
            3 => taskService.GetNotDoneTasks(),
            4 => taskService.GetHighPriorityTasks(),
            _ => new List<TaskItem>()
        };

        ConsoleHelper.PrintTasks(tasks);
    }

    private static void EditTask(TaskService taskService)
    {
        int id = ConsoleHelper.ReadInt("Введите ID задачи: ");

        var task = taskService.GetById(id);

        if (task == null)
        {
            Console.WriteLine("Задача не найдена.");
            return;
        }

        Console.WriteLine("Оставьте поле пустым, если не хотите его менять.");

        string title = ConsoleHelper.ReadString("Новое название: ");
        string description = ConsoleHelper.ReadString("Новое описание: ");

        Console.Write("Изменить приоритет? y/n: ");
        bool changePriority = Console.ReadLine()?.ToLower() == "y";

        TaskPriority? priority = null;

        if (changePriority)
            priority = ConsoleHelper.ReadPriority();

        Console.Write("Изменить статус? y/n: ");
        bool changeStatus = Console.ReadLine()?.ToLower() == "y";

        TaskState? status = null;

        if (changeStatus)
            status = ConsoleHelper.ReadStatus();

        bool result = taskService.EditTask(id, title, description, priority, status);

        Console.WriteLine(result ? "Задача изменена." : "Ошибка редактирования.");
    }

    private static void DeleteTask(TaskService taskService)
    {
        int id = ConsoleHelper.ReadInt("Введите ID задачи: ");

        bool result = taskService.DeleteTask(id);

        Console.WriteLine(result ? "Задача удалена." : "Задача не найдена.");
    }

    private static void SearchTasks(TaskService taskService)
    {
        Console.WriteLine("\n1. По названию");
        Console.WriteLine("2. По статусу");
        Console.WriteLine("3. По приоритету");

        int choice = ConsoleHelper.ReadInt("Ваш выбор: ");

        List<TaskItem> result;

        switch (choice)
        {
            case 1:
                string title = ConsoleHelper.ReadString("Введите название или часть названия: ");
                result = taskService.SearchByTitle(title);
                break;

            case 2:
                TaskState status = ConsoleHelper.ReadStatus();
                result = taskService.SearchByStatus(status);
                break;

            case 3:
                TaskPriority priority = ConsoleHelper.ReadPriority();
                result = taskService.SearchByPriority(priority);
                break;

            default:
                Console.WriteLine("Некорректный выбор.");
                return;
        }

        ConsoleHelper.PrintTasks(result);
    }
}