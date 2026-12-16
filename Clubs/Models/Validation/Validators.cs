using Clubs.Models.Dto;
using FluentValidation;

namespace Clubs.Models.Validation;

public class CreateClubValidator : AbstractValidator<CreateClubDto>
{
    private readonly string[] _categories = { "Спорт", "IT", "Мистецтво", "Музика", "Наука" };
    private readonly string[] _days = { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday" };

    public CreateClubValidator()
    {
        RuleFor(x => x.Name).NotEmpty().Length(3, 50);
        RuleFor(x => x.Category).Must(c => _categories.Contains(c))
            .WithMessage("Допустимі категорії: Спорт, IT, Мистецтво, Музика, Наука");
        RuleFor(x => x.DayOfWeek).Must(d => _days.Contains(d, StringComparer.OrdinalIgnoreCase))
            .WithMessage("Вкажіть день тижня англійською (наприклад, Monday)");
        RuleFor(x => x.Capacity).InclusiveBetween(1, 30);
    }
}

public class UpdateClubValidator : AbstractValidator<UpdateClubDto>
{
    private readonly string[] _categories = { "Спорт", "IT", "Мистецтво", "Музика", "Наука" };
    private readonly string[] _days = { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday" };

    public UpdateClubValidator()
    {
        RuleFor(x => x.Name).NotEmpty().Length(3, 50);
        RuleFor(x => x.Category).Must(c => _categories.Contains(c))
            .WithMessage("Допустимі категорії: Спорт, IT, Мистецтво, Музика, Наука");
        RuleFor(x => x.DayOfWeek).Must(d => _days.Contains(d, StringComparer.OrdinalIgnoreCase))
            .WithMessage("Вкажіть день тижня англійською (наприклад, Monday)");
        RuleFor(x => x.Capacity).InclusiveBetween(1, 30);
    }
}

public class ClubFilterValidator : AbstractValidator<ClubFilterDto>
{
    public ClubFilterValidator()
    {
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 50);
    }
}

public class CreateEnrollmentValidator : AbstractValidator<CreateEnrollmentDto>
{
    public CreateEnrollmentValidator()
    {
        RuleFor(x => x.Grade).InclusiveBetween(1, 11);
    }
}

public class RegisterValidator : AbstractValidator<RegisterDto>
{
    public RegisterValidator()
    {
        RuleFor(x => x.Username).NotEmpty().MinimumLength(3);
        RuleFor(x => x.StudentName).NotEmpty().Length(2, 50);
        RuleFor(x => x.Password).NotEmpty().MinimumLength(6);
    }
}