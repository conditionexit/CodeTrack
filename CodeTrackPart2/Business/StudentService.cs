using CodeTrackPart2.DataAccess;
using CodeTrackPart2.Domain;

namespace CodeTrackPart2.Business;

public class StudentService
{
    private readonly IRepository<Student> _repository;
    private readonly Action<string>? _logger;

    public event EventHandler<StudentEventArgs>? StudentRegistered;

    public StudentService(IRepository<Student> repository, Action<string>? logger = null)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<Result<Student>> AddStudentAsync(Student student)
    {
        string? error = ValidateStudent(student);
        if (error != null)
        {
            _logger?.Invoke($"Xəta: {error}");
            return Result<Student>.Failure(error);
        }

        var existingStudents = await _repository.GetAllAsync();
        bool emailExists = existingStudents.Any(
            s => s.Email.Equals(student.Email, StringComparison.OrdinalIgnoreCase));

        if (emailExists)
        {
            const string duplicateError = "Bu email artıq qeydiyyatdadır!";
            _logger?.Invoke($"Xəta: {duplicateError}");
            return Result<Student>.Failure(duplicateError);
        }

        await _repository.AddAsync(student);
        _logger?.Invoke($"Əlavə olundu: {student.FullName} ({student.GroupName}, GPA: {student.Gpa})");
        StudentRegistered?.Invoke(this, new StudentEventArgs(student));

        return Result<Student>.Success(student);
    }

    public async Task<List<Student>> GetTopStudentsAsync(int n)
    {
        var students = await _repository.GetAllAsync();

        return students
            .Where(s => s.IsActive)
            .OrderByDescending(s => s.Gpa)
            .Take(n)
            .ToList();
    }

    public async Task<List<Student>> GetByGroupAsync(string grp)
    {
        var students = await _repository.GetAllAsync();

        return students
            .Where(s => s.GroupName.Equals(grp, StringComparison.OrdinalIgnoreCase))
            .OrderBy(s => s.FullName)
            .ToList();
    }

    public async Task<Dictionary<string, double>> GetGroupAveragesAsync()
    {
        var students = await _repository.GetAllAsync();

        return students
            .GroupBy(s => s.GroupName)
            .ToDictionary(g => g.Key, g => g.Average(s => s.Gpa));
    }

    public async Task<List<Student>> SearchAsync(Func<Student, bool> f)
    {
        var students = await _repository.GetAllAsync();

        return students
            .Where(f)
            .ToList();
    }

    // Modul 3 — Əlavə LINQ hesabatları
    public async Task<List<string>> GetScholarshipListAsync()
    {
        var students = await _repository.GetAllAsync();

        return students
            .Where(s => s.IsActive && s.Gpa >= 90)
            .OrderByDescending(s => s.Gpa)
            .Select(s => $"{s.FullName} ({s.GroupName} - {s.Gpa})")
            .ToList();
    }

    public async Task<string> GetSummaryReportAsync()
    {
        var students = await _repository.GetAllAsync();

        if (students.Count == 0)
            return "Sistemdə hələ tələbə yoxdur.";

        int totalCount = students.Count();
        int activeCount = students.Count(s => s.IsActive);
        double averageGpa = students.Average(s => s.Gpa);
        var topStudent = students.OrderByDescending(s => s.Gpa).FirstOrDefault();

        return $"Ümumi: {totalCount} | Aktiv: {activeCount} | Orta GPA: {averageGpa:F2} | Ən yüksək bal: {topStudent?.FullName} ({topStudent?.Gpa})";
    }

    // Modul 4 — Asinxron toplu emal (Task.WhenAll & CancellationToken)
    public async Task<List<Result<Student>>> RegisterBatchAsync(List<Student> students, CancellationToken ct = default)
    {
        var existingStudents = await _repository.GetAllAsync();
        var existingEmails = existingStudents
            .Select(s => s.Email)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var checkTasks = students.Select(async student =>
        {
            await Task.Delay(150, ct);

            string? error = ValidateStudent(student);
            if (error != null)
                return Result<Student>.Failure(error);

            if (existingEmails.Contains(student.Email))
                return Result<Student>.Failure("Bu email artıq qeydiyyatdadır!");

            return Result<Student>.Success(student);
        });

        var checkResults = await Task.WhenAll(checkTasks);

        // Fayla yazmazdan əvvəl əlavə yoxlama simulyasiyası
        await Task.Delay(150, ct);

        var finalResults = new List<Result<Student>>();
        var validToSave = new List<Student>();
        var batchEmails = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var result in checkResults)
        {
            if (!result.IsSuccess || result.Data == null)
            {
                _logger?.Invoke($"Xəta: {result.ErrorMessage}");
                finalResults.Add(result);
                continue;
            }

            if (!batchEmails.Add(result.Data.Email))
            {
                const string duplicateError = "Bu email artıq qeydiyyatdadır!";
                _logger?.Invoke($"Xəta: {duplicateError}");
                finalResults.Add(Result<Student>.Failure(duplicateError));
                continue;
            }

            validToSave.Add(result.Data);
            finalResults.Add(result);
        }

        // Fayla yazmanı sonda tək dəfə edirik
        await _repository.AddRangeAsync(validToSave);

        foreach (var saved in validToSave)
        {
            _logger?.Invoke($"Toplu əlavə olundu: {saved.FullName} ({saved.GroupName}, GPA: {saved.Gpa})");
            StudentRegistered?.Invoke(this, new StudentEventArgs(saved));
        }

        return finalResults;
    }

    private static string? ValidateStudent(Student student)
    {
        if (string.IsNullOrWhiteSpace(student.FullName))
            return "Tələbənin adı boş ola bilməz.";

        if (string.IsNullOrWhiteSpace(student.Email) || !student.Email.Contains('@'))
            return $"'{student.Email}' düzgün email deyil.";

        if (student.Gpa < 0 || student.Gpa > 100)
            return $"GPA 0-100 aralığında olmalıdır ({student.Gpa}).";

        return null;
    }
}
