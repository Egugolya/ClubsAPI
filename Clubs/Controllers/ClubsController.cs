using System.Security.Claims;
using AutoMapper;
using Clubs.Models;
using Clubs.Models.Dto;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Clubs.Controllers;

[ApiController]
[Route("api/clubs")]
public class ClubsController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IMapper _mapper;
    private readonly IValidator<CreateClubDto> _createValidator;
    private readonly IValidator<UpdateClubDto> _updateValidator;
    private readonly IValidator<ClubFilterDto> _filterValidator;
    private readonly IValidator<CreateEnrollmentDto> _enrollValidator;

    public ClubsController(
        AppDbContext db,
        IMapper mapper,
        IValidator<CreateClubDto> createValidator,
        IValidator<UpdateClubDto> updateValidator,
        IValidator<ClubFilterDto> filterValidator,
        IValidator<CreateEnrollmentDto> enrollValidator)
    {
        _db = db;
        _mapper = mapper;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
        _filterValidator = filterValidator;
        _enrollValidator = enrollValidator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] ClubFilterDto filter)
    {
        var check = await _filterValidator.ValidateAsync(filter);
        if (!check.IsValid)
            return ValidationProblem(new ValidationProblemDetails(check.ToDictionary()));

        var query = _db.Clubs.Include(c => c.Enrollments).AsQueryable();

        if (!string.IsNullOrEmpty(filter.Category))
            query = query.Where(c => c.Category == filter.Category);

        if (!string.IsNullOrEmpty(filter.Day))
            query = query.Where(c => c.DayOfWeek.ToLower() == filter.Day.ToLower());

        if (filter.OnlyFree == true)
            query = query.Where(c => c.Capacity > c.Enrollments.Count);

        var total = await query.CountAsync();
        var items = await query
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();

        return Ok(new
        {
            items = _mapper.Map<List<ClubDto>>(items),
            totalCount = total,
            page = filter.Page,
            pageSize = filter.PageSize
        });
    }

    [HttpGet("popular")]
    public async Task<IActionResult> GetPopular()
    {
        var clubs = await _db.Clubs
            .Include(c => c.Enrollments)
            .OrderByDescending(c => c.Enrollments.Count)
            .Take(3)
            .ToListAsync();

        return Ok(_mapper.Map<List<ClubDto>>(clubs));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var club = await _db.Clubs.Include(c => c.Enrollments).FirstOrDefaultAsync(c => c.Id == id);
        if (club == null)
            return Problem("Гурток не знайдено", statusCode: 404);

        return Ok(_mapper.Map<ClubDto>(club));
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateClubDto dto)
    {
        var check = await _createValidator.ValidateAsync(dto);
        if (!check.IsValid)
            return ValidationProblem(new ValidationProblemDetails(check.ToDictionary()));

        var club = _mapper.Map<Club>(dto);
        _db.Clubs.Add(club);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = club.Id }, _mapper.Map<ClubDto>(club));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateClubDto dto)
    {
        var check = await _updateValidator.ValidateAsync(dto);
        if (!check.IsValid)
            return ValidationProblem(new ValidationProblemDetails(check.ToDictionary()));

        var club = await _db.Clubs.Include(c => c.Enrollments).FirstOrDefaultAsync(c => c.Id == id);
        if (club == null)
            return Problem("Гурток не знайдено", statusCode: 404);

        if (dto.Capacity < club.Enrollments.Count)
            return Problem($"Не можна зменшити кількість місць нижче {club.Enrollments.Count}", statusCode: 409);

        _mapper.Map(dto, club);
        await _db.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var club = await _db.Clubs.FindAsync(id);
        if (club == null)
            return Problem("Гурток не знайдено", statusCode: 404);

        _db.Clubs.Remove(club);
        await _db.SaveChangesAsync();

        return NoContent();
    }

    [HttpGet("{id}/enrollments")]
    public async Task<IActionResult> GetEnrollments(int id)
    {
        if (!await _db.Clubs.AnyAsync(c => c.Id == id))
            return Problem("Гурток не знайдено", statusCode: 404);

        var list = await _db.Enrollments.Where(e => e.ClubId == id).ToListAsync();
        return Ok(_mapper.Map<List<EnrollmentDto>>(list));
    }

    [Authorize]
    [HttpPost("{id}/enrollments")]
    public async Task<IActionResult> Enroll(int id, CreateEnrollmentDto dto)
    {
        var check = await _enrollValidator.ValidateAsync(dto);
        if (!check.IsValid)
            return ValidationProblem(new ValidationProblemDetails(check.ToDictionary()));

        var club = await _db.Clubs.Include(c => c.Enrollments).FirstOrDefaultAsync(c => c.Id == id);
        if (club == null)
            return Problem("Гурток не знайдено", statusCode: 404);

        if (club.Enrollments.Count >= club.Capacity)
            return Problem("У цьому гуртку більше немає вільних місць", statusCode: 409);

        var studentName = User.FindFirst("student_name")!.Value;
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        if (club.Enrollments.Any(e => e.StudentName == studentName && e.Grade == dto.Grade))
            return Problem("Ви вже записані на цей гурток", statusCode: 409);

        var enrollment = new Enrollment
        {
            ClubId = id,
            UserId = userId,
            StudentName = studentName,
            Grade = dto.Grade,
            CreatedAt = DateTime.UtcNow
        };

        _db.Enrollments.Add(enrollment);
        await _db.SaveChangesAsync();

        return Created($"/api/enrollments/{enrollment.Id}", _mapper.Map<EnrollmentDto>(enrollment));
    }
}