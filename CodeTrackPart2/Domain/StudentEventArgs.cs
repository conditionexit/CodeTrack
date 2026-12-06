namespace CodeTrackPart2.Domain;

public class StudentEventArgs : EventArgs
{
    public Student Student { get; }
    public DateTime RegisteredAt { get; }

    public StudentEventArgs(Student student)
    {
        Student = student;
        RegisteredAt = DateTime.Now;
    }
}
