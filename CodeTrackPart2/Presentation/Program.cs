using System.Text;
using CodeTrackPart2.Business;
using CodeTrackPart2.DataAccess;
using CodeTrackPart2.Domain;

namespace CodeTrackPart2.Presentation;

class Program
{
    static async Task Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        string dataFolder = "Data";
        string studentsPath = Path.Combine(dataFolder, "students.json");
        string auditLogPath = Path.Combine(dataFolder, "audit.log");

        // Hər işə salmada təmiz test üçün köhnə faylları silirik
        if (File.Exists(studentsPath)) File.Delete(studentsPath);
        if (File.Exists(auditLogPath)) File.Delete(auditLogPath);

        var repo = new JsonRepository<Student>(dataFolder, "students.json");
        var service = new StudentService(repo, msg => Console.WriteLine($"[LOG] {msg}"));
        var auditLogService = new AuditLogService();

        // Modul 2 — Hadisəyə (EventHandler) 2 abunəçi qoşuruq
        var auditWriteTasks = new List<Task>();
        var auditLock = new SemaphoreSlim(1, 1);

        service.StudentRegistered += (sender, e) =>
        {
            Console.WriteLine($"[XOŞ GƏLDİN] {e.Student.FullName}, Code Academy {e.Student.GroupName} qrupuna xoş gəldin!");
        };

        service.StudentRegistered += (sender, e) =>
        {
            string logLine = $"[{e.RegisteredAt:yyyy-MM-dd HH:mm:ss}] REGISTER | {e.Student.FullName} | {e.Student.GroupName} | GPA: {e.Student.Gpa}{Environment.NewLine}";

            auditWriteTasks.Add(Task.Run(async () =>
            {
                await auditLock.WaitAsync();
                try
                {
                    await File.AppendAllTextAsync(auditLogPath, logLine, Encoding.UTF8);
                }
                finally
                {
                    auditLock.Release();
                }
            }));
        };

        // Modul 1 — Result<T> və təkrar email yoxlaması
        Console.WriteLine("=== Modul 1 & 2: Qeydiyyat, Result<T> və EventHandler ===");

        var initialStudents = new List<Student>
        {
            new() { FullName = "Aysel Məmmədova", Email = "aysel@code.edu.az", GroupName = "Backend", Gpa = 94.5 },
            new() { FullName = "Murad Əliyev", Email = "murad@code.edu.az", GroupName = "Data", Gpa = 91.0 },
            new() { FullName = "Leyla Həsənova", Email = "leyla@code.edu.az", GroupName = "Frontend", Gpa = 86.0 },
            new() { FullName = "Tural İsmayılov", Email = "tural@code.edu.az", GroupName = "Data", Gpa = 96.0, IsActive = false }
        };

        foreach (var student in initialStudents)
        {
            await service.AddStudentAsync(student);
        }

        var duplicateStudent = new Student
        {
            FullName = "Aysel Klon",
            Email = "aysel@code.edu.az",
            GroupName = "Backend",
            Gpa = 88.0
        };

        var dupResult = await service.AddStudentAsync(duplicateStudent);
        Console.WriteLine($"Təkrar email testi -> IsSuccess: {dupResult.IsSuccess} | Error: \"{dupResult.ErrorMessage}\"");

        // Modul 3 — Əlavə LINQ hesabatları
        Console.WriteLine("\n=== Modul 3: Təqaüd Siyahısı və Ümumi Hesabat ===");

        var scholarshipList = await service.GetScholarshipListAsync();
        Console.WriteLine("Təqaüd alanlar:");
        foreach (var item in scholarshipList)
        {
            Console.WriteLine($"- {item}");
        }

        string summary = await service.GetSummaryReportAsync();
        Console.WriteLine($"Hesabat: {summary}");

        // Modul 4 — Asinxron toplu emal (Task.WhenAll & CancellationToken)
        Console.WriteLine("\n=== Modul 4: Toplu Qeydiyyat (Normal) ===");

        var batchStudents = new List<Student>
        {
            new() { FullName = "Rəşad Quliyev", Email = "resad@code.edu.az", GroupName = "Backend", Gpa = 92.0 },
            new() { FullName = "Nigar Kərimova", Email = "nigar@code.edu.az", GroupName = "Frontend", Gpa = 89.5 },
            new() { FullName = "Səhv Tələbə", Email = "pis-email", GroupName = "Data", Gpa = 75.0 }
        };

        var batchResults = await service.RegisterBatchAsync(batchStudents);
        Console.WriteLine($"Toplu emal bitdi: {batchResults.Count(r => r.IsSuccess)} uğurlu, {batchResults.Count(r => !r.IsSuccess)} xətalı.");

        Console.WriteLine("\n=== Modul 4: Timeout Sınağı (200ms) ===");

        var timeoutBatch = new List<Student>
        {
            new() { FullName = "Elvin Məmmədli", Email = "elvin@code.edu.az", GroupName = "Backend", Gpa = 85.0 },
            new() { FullName = "Səbinə Əliyeva", Email = "sebina@code.edu.az", GroupName = "Data", Gpa = 93.0 }
        };

        using var cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(200));
        try
        {
            await service.RegisterBatchAsync(timeoutBatch, cts.Token);
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("[XƏBƏRDARLIQ] Toplu qeydiyyat vaxt limitinə (200ms) görə ləğv edildi!");
        }

        // Modul 5 — StreamReader ilə audit.log axtarışı
        await Task.WhenAll(auditWriteTasks);

        Console.WriteLine("\n=== Modul 5: audit.log Axtarışı (Backend Qrupu) ===");
        var backendLogs = await auditLogService.SearchByGroupAsync(auditLogPath, "Backend");
        foreach (var line in backendLogs)
        {
            Console.WriteLine(line);
        }
    }
}
