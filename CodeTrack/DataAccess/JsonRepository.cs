using System.Text.Json;
using CodeTrack.Domain;

namespace CodeTrack.DataAccess;

public class JsonRepository<T> : IRepository<T> where T : BaseEntity
{
    private readonly string _filePath;
    private readonly JsonSerializerOptions _jsonOptions = new() { WriteIndented = true };

    public JsonRepository(string folderName, string fileName)
    {
        if (!Directory.Exists(folderName))
            Directory.CreateDirectory(folderName);

        _filePath = Path.Combine(folderName, fileName); // Nie combine? nie elnen // yazmiriq?
    }
    
    //  Reads every saved record from the JSON file and turns it back into a C# List<T>.
    public async Task<List<T>> GetAllAsync()
    {
        if (!File.Exists(_filePath))
            return new List<T>();

        string json = await File.ReadAllTextAsync(_filePath);

        if (string.IsNullOrWhiteSpace(json))
            return new List<T>();

        return JsonSerializer.Deserialize<List<T>>(json, _jsonOptions) ?? new List<T>();
        //  Converts the JSON text back into List<T> objects. The ?? new List<T>() guarantees we never return null even if the file contains "null"
    }

    public async Task<T?> GetByIdAsync(int id)
    {
        var items = await GetAllAsync();
        return items.FirstOrDefault(x => x.Id == id); // What does FirstOrDefault return?
    }

    public async Task AddAsync(T item)
    {
        var items = await GetAllAsync();

        //item.Id = items.Count == 0 ? 1 : items.Max(x => x.Id) + 1;
        if (items.Count == 0)
            item.Id = 1; // If it's empty, assign ID 1 to our new item. 
                         //Because there's no existing ID to build upon
        else
            item.Id = items.Max(x => x.Id) + 1; // if not, find the largest id and increment it, then assign it
        
        items.Add(item); //Using List's Add method to add the new object to the in memory List

        string json = JsonSerializer.Serialize(items, _jsonOptions); //Convert to updated list back to formatted Json
        await File.WriteAllTextAsync(_filePath, json); // Write back to disk
        
        // if we only used item.Id = items.Count + 1 we would fail to guarantee unique ids if some elements got deleted
        /*
         For example:
           - Existing IDs: 1, 2, 5
           - Count: 3
           - New ID using Count + 1: 4
         */
    }
}
