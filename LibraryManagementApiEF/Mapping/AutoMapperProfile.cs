using AutoMapper;
using LibraryManagementApiEF.Dtos.Author;
using LibraryManagementApiEF.Dtos.Book;
using LibraryManagementApiEF.Models;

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

        CreateMap<CreateLibraryBranchDto, LibraryBranch>()
            .ForAllMembers(o => o.Condition((src, dest, srcMember) => srcMember != null));

        CreateMap<UpdateLibraryBranchDto, LibraryBranch>()
            .ForAllMembers(o => o.Condition((src, dest, srcMember) => srcMember != null));

        CreateMap<LibraryBranch, LibraryBranchDto>();

        CreateMap<CreateCustomerDto, Customer>()
            .ForMember(d => d.FirstName, o => o.MapFrom(s => s.FirstName.Trim()))
            .ForMember(d => d.LastName, o => o.MapFrom(s => s.LastName.Trim()))
            .ForMember(d => d.ContactNumber, o => o.MapFrom(s => s.ContactNumber.Trim()))
            .ForMember(d => d.Email, o => o.MapFrom(s => s.Email.Trim()));

        CreateMap<UpdateCustomerDto, Customer>()
            .ForMember(d => d.ContactNumber, o => o.MapFrom(s => s.ContactNumber.Trim()))
            .ForMember(d => d.Email, o => o.MapFrom(s => s.Email.Trim()));

        CreateMap<Customer, CustomerDto>()
            .ForMember(d => d.FirstName, o => o.MapFrom(s => s.FirstName.Trim()))
            .ForMember(d => d.LastName, o => o.MapFrom(s => s.LastName.Trim()))
            .ForMember(d => d.ContactNumber, o => o.MapFrom(s => s.ContactNumber.Trim()))
            .ForMember(d => d.Email, o => o.MapFrom(s => s.Email.Trim()));
    }
}