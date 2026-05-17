using System.Text.Json;
using TaskHub.Models;

namespace TaskHub.Services;

public class FileStorage : IDisposable
{
    private readonly string _filePath;
    private bool _disposed;

    public FileStorage(string filePath)
    {
        _filePath = filePath;
    }

    public async Task SaveAsync(List<TaskItem> tasks)
    {
        try
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            string json = JsonSerializer.Serialize(tasks, options);

            await File.WriteAllTextAsync(_filePath, json);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при сохранении файла: {ex.Message}");
        }
    }

    public async Task<List<TaskItem>> LoadAsync()
    {
        try
        {
            if (!File.Exists(_filePath))
                return new List<TaskItem>();

            string json = await File.ReadAllTextAsync(_filePath);

            var tasks = JsonSerializer.Deserialize<List<TaskItem>>(json);

            return tasks ?? new List<TaskItem>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при загрузке файла: {ex.Message}");
            return new List<TaskItem>();
        }
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        _disposed = true;
    }
}