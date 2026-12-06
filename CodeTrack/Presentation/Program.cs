using System.Text;
using CodeTrack.Business;
using CodeTrack.DataAccess;
using CodeTrack.Domain;


namespace CodeTrack.Presentation;

class Program
{
    static async Task Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        // Hər işə salmada təmiz test məlumatı üçün köhnə faylı silirik
        string dataPath = Path.Combine("Data", "students.json");
        if (File.Exists(dataPath))
            File.Delete(dataPath);

        var repo = new JsonRepository<Student>("Data", "students.json");
        var service = new StudentService(repo, msg => Console.WriteLine($"[LOG] {msg}"));
        
        // Test 1

        Console.WriteLine("=== 1. Tələbələrin Qeydiyyatı ===");

        var testStudents = new List<Student>
        {
            new() { FullName = "Aysel Məmmədova", Email = "aysel@code.edu.az", Group = new Group { GroupName = "Backend" }, Gpa = 94.5 },
            new() { FullName = "Murad Əliyev", Email = "murad@code.edu.az", Group = new Group { GroupName = "Data" }, Gpa = 91.0 },
            new() { FullName = "Leyla Həsənova", Email = "leyla@code.edu.az", Group = new Group { GroupName = "Frontend" }, Gpa = 86.0 },
            new() { FullName = "Rəşad Quliyev", Email = "resad@code.edu.az", Group = new Group { GroupName = "Backend" }, Gpa = 82.5 },
            new() { FullName = "Nigar Kərimova", Email = "nigar@code.edu.az", Group = new Group { GroupName = "Frontend" }, Gpa = 82.0 },
            new() { FullName = "Tural İsmayılov", Email = "tural@code.edu.az", Group = new Group { GroupName = "Data" }, Gpa = 96.0, IsActive = false },

            // Səhv məlumatlı test tələbələri
            new() { FullName = "Səhv Email", Email = "sehv-email.az", Group = new Group { GroupName = "Backend" }, Gpa = 80.0 },
            new() { FullName = "Səhv GPA", Email = "gpa@code.edu.az", Group = new Group { GroupName = "Data" }, Gpa = 120.0 }
        };

        foreach (var student in testStudents)
        {
            await service.AddStudentAsync(student);
        }
        
        // Test 2

        Console.WriteLine("\n=== 2. Ən Yüksək GPA-lı İlk 3 Aktiv Tələbə ===");
        var topStudents = await service.GetTopStudentsAsync(3);
        foreach (var s in topStudents)
        {
            Console.WriteLine($"{s.Id}. {s.FullName} ({s.Group.GroupName}) - GPA: {s.Gpa}");
        }
        
        // Test 3

        Console.WriteLine("\n=== 3. Backend Qrupu (Ad Sırası ilə) ===");
        var backendStudents = await service.GetByGroupAsync("Backend");
        foreach (var s in backendStudents)
        {
            Console.WriteLine($"- {s.FullName} | {s.Email} | GPA: {s.Gpa}");
        }
        
        // Test 4
            
        Console.WriteLine("\n=== 4. Qruplar üzrə Orta GPA ===");
        var averages = await service.GetGroupAveragesAsync();
        foreach (var item in averages)
        {
            Console.WriteLine($"{item.Key}: {item.Value:F2}");
        }

        // Test 5
        
        Console.WriteLine("\n=== 5. Axtarış (GPA >= 90 və Aktiv) ===");
        var found = await service.SearchAsync(s => s.Gpa >= 90 && s.IsActive);
        foreach (var s in found)
        {
            Console.WriteLine($"Tapıldı: {s.FullName} ({s.Gpa})");
        }
        
        
    }
}
