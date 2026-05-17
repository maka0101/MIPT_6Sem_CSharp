using TaskHub.Models;
using System.Globalization;

namespace TaskHub.Utils;

public static class ConsoleHelper
{
    public static string ReadString(string message)
    {
        Console.Write(message);
        return Console.ReadLine() ?? string.Empty;
    }

    public static int ReadInt(string message)
    {
        while (true)
        {
            Console.Write(message);
            string? input = Console.ReadLine();

            if (int.TryParse(input, out int value))
                return value;

            Console.WriteLine("Введите корректное число.");
        }
    }

    public static DateTime ReadDateTime(string message)
    {
        string[] formats =
        {
            "dd.MM.yyyy HH:mm",
            "dd.MM.yyyy H:mm",
            "dd.MM.yyyy",
            "yyyy-MM-dd HH:mm",
            "yyyy-MM-dd"
        };

        while (true)
        {
            Console.Write(message);
            string? input = Console.ReadLine();

            if (DateTime.TryParseExact(
                    input,
                    formats,
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None,
                    out DateTime date))
            {
                return date;
            }

            Console.WriteLine("Введите дату в формате: 20.05.2026 18:30");
        }
    }

    public static TaskPriority ReadPriority()
    {
        while (true)
        {
            Console.WriteLine("Выберите приоритет:");
            Console.WriteLine("1 - Low");
            Console.WriteLine("2 - Medium");
            Console.WriteLine("3 - High");

            int value = ReadInt("Ваш выбор: ");

            if (Enum.IsDefined(typeof(TaskPriority), value))
                return (TaskPriority)value;

            Console.WriteLine("Некорректный приоритет.");
        }
    }

    public static TaskState ReadStatus()
    {
        while (true)
        {
            Console.WriteLine("Выберите статус:");
            Console.WriteLine("1 - New");
            Console.WriteLine("2 - InProgress");
            Console.WriteLine("3 - Done");

            int value = ReadInt("Ваш выбор: ");

            if (Enum.IsDefined(typeof(TaskState), value))
                return (TaskState)value;

            Console.WriteLine("Некорректный статус.");
        }
    }

    public static void PrintTasks(List<TaskItem> tasks)
    {
        if (tasks.Count == 0)
        {
            Console.WriteLine("Задачи не найдены.");
            return;
        }

        foreach (var task in tasks)
        {
            Console.WriteLine(task);
        }
    }
}