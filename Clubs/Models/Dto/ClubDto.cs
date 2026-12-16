namespace Clubs.Models.Dto;

public class ClubDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public string DayOfWeek { get; set; } = "";
    public int Capacity { get; set; }
    public int FreeSpots { get; set; }
}

public class CreateClubDto
{
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public string DayOfWeek { get; set; } = "";
    public int Capacity { get; set; }
}

public class UpdateClubDto
{
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public string DayOfWeek { get; set; } = "";
    public int Capacity { get; set; }
}

public class ClubFilterDto
{
    public string? Category { get; set; }
    public string? Day { get; set; }
    public bool? OnlyFree { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}