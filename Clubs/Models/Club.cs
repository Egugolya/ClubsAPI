namespace Clubs.Models;

public class Club
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public string DayOfWeek { get; set; } = "";
    public int Capacity { get; set; }

    public List<Enrollment> Enrollments { get; set; } = new();
}