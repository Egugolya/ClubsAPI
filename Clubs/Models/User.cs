namespace Clubs.Models;

public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = "";
    public string StudentName { get; set; } = "";
    public string PasswordHash { get; set; } = "";
}