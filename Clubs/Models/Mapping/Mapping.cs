using AutoMapper;
using Clubs.Models.Dto;

namespace Clubs.Models.Mapping;

public class Mapping : Profile
{
    public Mapping()
    {
        CreateMap<Club, ClubDto>()
            .ForMember(dest => dest.FreeSpots, opt => opt.MapFrom(src => src.Capacity - src.Enrollments.Count));

        CreateMap<CreateClubDto, Club>();
        CreateMap<UpdateClubDto, Club>();
        CreateMap<Enrollment, EnrollmentDto>();
    }
}