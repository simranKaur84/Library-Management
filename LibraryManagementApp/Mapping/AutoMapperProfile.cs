using AutoMapper;
using LibraryManagementApp.Dtos.Author;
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

        CreateMap<CreateAuthorDto, Author>()
        .ForMember(d => d.Name, o => o.MapFrom(s => (s.Name ?? "").Trim()));

        CreateMap<UpdateAuthorDto, Author>()
        .ForMember(d => d.Name, o => o.MapFrom(s => (s.Name ?? "").Trim()));

        CreateMap<Author, AuthorDto>();

    }
}