using System.Text.RegularExpressions;

namespace CodeTrack.Domain;

public class Student : BaseEntity
{
    public string FullName { get; set; } 
    public string Email { get; set; }
    public Group Group { get; set; }
    public double Gpa { get; set; }
    public bool IsActive { get; set; } = true; // student is studying at code academy or has graduated / failed or etc.
}
