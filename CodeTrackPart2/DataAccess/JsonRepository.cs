using System.Text.Json;
using CodeTrackPart2.Domain;

namespace CodeTrackPart2.DataAccess;

public class JsonRepository<T> : IRepository<T> where T : BaseEntity
{
    private readonly string _filePath;
    private readonly SemaphoreSlim _semaphore = new(1, 1);
    private readonly JsonSerializerOptions _jsonOptions = new() { WriteIndented = true };

    public JsonRepository(string folderName, string fileName)
    {
        if (!Directory.Exists(folderName))
            Directory.CreateDirectory(folderName);

        _filePath = Path.Combine(folderName, fileName);
    }

    public async Task<List<T>> GetAllAsync()
    {
        await _semaphore.WaitAsync();
        try
        {
            return await ReadFromFileAsync();
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task<T?> GetByIdAsync(int id)
    {
        var items = await GetAllAsync();
        return items.FirstOrDefault(x => x.Id == id);
    }

    public async Task AddAsync(T item)
    {
        await _semaphore.WaitAsync();
        try
        {
            var items = await ReadFromFileAsync();
            item.Id = items.Count == 0 ? 1 : items.Max(x => x.Id) + 1;
            items.Add(item);

            await WriteToFileAsync(items);
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task AddRangeAsync(List<T> newItems)
    {
        if (newItems.Count == 0)
            return;

        await _semaphore.WaitAsync();
        try
        {
            var items = await ReadFromFileAsync();
            int nextId = items.Count == 0 ? 1 : items.Max(x => x.Id) + 1;

            foreach (var item in newItems)
            {
                item.Id = nextId++;
                items.Add(item);
            }

            await WriteToFileAsync(items);
        }
        finally
        {
            _semaphore.Release();
        }
    }

    private async Task<List<T>> ReadFromFileAsync()
    {
        if (!File.Exists(_filePath))
            return new List<T>();

        string json = await File.ReadAllTextAsync(_filePath);

        if (string.IsNullOrWhiteSpace(json))
            return new List<T>();

        return JsonSerializer.Deserialize<List<T>>(json, _jsonOptions) ?? new List<T>();
    }

    private async Task WriteToFileAsync(List<T> items)
    {
        string json = JsonSerializer.Serialize(items, _jsonOptions);
        await File.WriteAllTextAsync(_filePath, json);
    }
}
