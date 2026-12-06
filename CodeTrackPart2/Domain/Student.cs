namespace CodeTrackPart2.Domain;

public class Student : BaseEntity
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string GroupName { get; set; } = string.Empty;
    public double Gpa { get; set; }
    public bool IsActive { get; set; } = true;
}
