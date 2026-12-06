using CodeTrack.DataAccess;
using CodeTrack.Domain;

namespace CodeTrack.Business;

public class StudentService
{
    private readonly IRepository<Student> _repository;
    private readonly Action<string>? _logger;

    public StudentService(IRepository<Student> repository, Action<string>? logger = null)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<bool> AddStudentAsync(Student student)
    {
        if (string.IsNullOrWhiteSpace(student.FullName))
        {
            _logger?.Invoke("Xəta: Tələbənin adı boş ola bilməz.");
            return false;
        }

        if (string.IsNullOrWhiteSpace(student.Email) || !student.Email.Contains('@'))
        {
            _logger?.Invoke($"Xəta: '{student.Email}' düzgün email deyil.");
            return false;
        }

        if (student.Gpa < 0 || student.Gpa > 100)
        {
            _logger?.Invoke($"Xəta: GPA 0-100 aralığında olmalıdır ({student.Gpa}).");
            return false;
        }
        
        await _repository.AddAsync(student);
        _logger?.Invoke($"Əlavə olundu: {student.FullName} ({student.Group.GroupName}, GPA: {student.Gpa})");
        return true;
    }

    public async Task<List<Student>> GetTopStudentsAsync(int n)
    {
        var students = await _repository.GetAllAsync();

        return students
            .Where(s => s.IsActive)
            .OrderByDescending(s => s.Gpa) // Nie Descanding?
            .Take(n)
            .ToList();
    }

    public async Task<List<Student>> GetByGroupAsync(string grp)
    {
        var students = await _repository.GetAllAsync();

        return students
            .Where(s => s.Group.GroupName.Equals(grp, StringComparison.OrdinalIgnoreCase))
            .OrderBy(s => s.FullName)
            .ToList();
    }

    public async Task<Dictionary<string, double>> GetGroupAveragesAsync()
    {
        var students = await _repository.GetAllAsync();

        return students
            .GroupBy(s => s.Group.GroupName)
            .ToDictionary(g => g.Key, g => g.Average(s => s.Gpa));
    }

    public async Task<List<Student>> SearchAsync(Func<Student, bool> f) // f here is short for function or filter and holds the lambda functuon passed by program.cs
    {
        var students = await _repository.GetAllAsync();

        return students
            .Where(f) // eg f can be s => s.Gpa >= 90 here
            .ToList();
    }
}
