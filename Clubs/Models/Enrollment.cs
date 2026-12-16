namespace Clubs.Models;

public class Enrollment
{
    public int Id { get; set; }
    public int ClubId { get; set; }
    public Club? Club { get; set; }

    public int UserId { get; set; }
    public string StudentName { get; set; } = "";
    public int Grade { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}