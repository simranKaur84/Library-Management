using AutoMapper;

public class AutoMapperProfile : Profile
{
    public AutoMapperProfile()
    {
        CreateMap<CreateBookDto, Book>()
        .ForMember(d => d.Title, o => o.MapFrom(s => s.Title.Trim()))
        .ForMember(d => d.ISBN, o => o.MapFrom(s => s.ISBN.Trim()))
        .ForMember(d => d.Genre, o => o.MapFrom(s => s.Genre.Trim()));

        CreateMap<UpdateBookDto, Book>()
        .ForMember(d => d.Title, o => o.MapFrom(s => s.Title.Trim()))
        .ForMember(d => d.ISBN, o => o.MapFrom(s => s.ISBN.Trim()));

    }
}