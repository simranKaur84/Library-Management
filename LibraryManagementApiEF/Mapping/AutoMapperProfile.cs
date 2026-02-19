using AutoMapper;
using LibraryManagementApiEF.Dtos.Author;
using LibraryManagementApiEF.Dtos.Book;
public class AutoMapperProfile : Profile
{
    public AutoMapperProfile()
    {
        CreateMap<CreateBookDto, Book>()
        .ForMember(d => d.Title, o => o.MapFrom(s => s.Title.Trim()))
        .ForMember(d => d.ISBN, o => o.MapFrom(s => s.ISBN.Trim()))
        .ForMember(d => d.Genre, o => o.MapFrom(s => s.Genre.Trim()));

        CreateMap<UpdateBookDto, Book>()
        .ForMember(d => d.ISBN, o => o.MapFrom(s => s.ISBN.Trim()));

        CreateMap<Book, BookDto>();

        CreateMap<CreateAuthorDto, Author>()
        .ForMember(d => d.Name, o => o.MapFrom(s => s.Name.Trim()))
        .ForMember(d => d.Nationality, o => o.MapFrom(s => s.Nationality.Trim()));

        CreateMap<UpdateAuthorDto, Author>()
        .ForMember(d => d.Name, o => o.MapFrom(s => s.Name.Trim()))
        .ForMember(d => d.Nationality, o => o.MapFrom(s => s.Nationality.Trim()));

        CreateMap<Author, AuthorDto>()
        .ForMember(d => d.Name, o => o.MapFrom(s => s.Name.Trim()));

    }
}