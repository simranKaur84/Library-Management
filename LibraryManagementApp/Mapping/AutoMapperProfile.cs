using AutoMapper;
using LibraryManagementApp.Dtos.Author;
using LibraryManagementApp.Dtos.Book;
using LibraryManagementApp.Dtos.Customer;
using LibraryManagementApp.Dtos.LibraryBranch;
using LibraryManagementApp.Models;

public class AutoMapperProfile : Profile
{
    public AutoMapperProfile()
    {
        CreateMap<CreateBookDto, Book>()
            .ForMember(d => d.Title, o => o.MapFrom(s => (s.Title ?? "").Trim()))
            .ForMember(d => d.ISBN, o => o.MapFrom(s => (s.ISBN ?? "").Trim()))
            .ForMember(d => d.Genre, o => o.MapFrom(s => (s.Genre ?? "").Trim()));

        CreateMap<UpdateBookDto, Book>()
            .ForMember(d => d.Title, o => o.MapFrom(s => (s.Title ?? "").Trim()))
            .ForMember(d => d.ISBN, o => o.MapFrom(s => (s.ISBN ?? "").Trim()));

        CreateMap<CreateAuthorDto, Author>()
            .ForMember(d => d.Name, o => o.MapFrom(s => (s.Name ?? "").Trim()));

        CreateMap<UpdateAuthorDto, Author>()
            .ForMember(d => d.Name, o => o.MapFrom(s => (s.Name ?? "").Trim()));

        CreateMap<Author, AuthorDto>();

        CreateMap<CreateCustomerDto, Customer>()
            .ForMember(d => d.FirstName, o => o.MapFrom(s => (s.FirstName ?? "").Trim()))
            .ForMember(d => d.LastName, o => o.MapFrom(s => (s.LastName ?? "").Trim()))
            .ForMember(d => d.ContactNumber, o => o.MapFrom(s => (s.ContactNumber ?? "").Trim()))
            .ForMember(d => d.Email, o => o.MapFrom(s => (s.Email ?? "").Trim()));

        CreateMap<UpdateCustomerDto, Customer>()
            .ForMember(d => d.ContactNumber, o => o.MapFrom(s => (s.ContactNumber ?? "").Trim()))
            .ForMember(d => d.Email, o => o.MapFrom(s => (s.Email ?? "").Trim()));

        CreateMap<Customer, CustomerDto>();

        CreateMap<CreateLibraryBranchDto, LibraryBranch>()
            .ForMember(d => d.Name, o => o.MapFrom(s => (s.Name ?? "").Trim()))
            .ForMember(d => d.Address, o => o.MapFrom(s => (s.Address ?? "").Trim()))
            .ForMember(d => d.City, o => o.MapFrom(s => (s.City ?? "").Trim()))
            .ForMember(d => d.ContactNumber, o => o.MapFrom(s => (s.ContactNumber ?? "").Trim()))
            .ForMember(d => d.WorkingHours, o => o.MapFrom(s => (s.WorkingHours ?? "").Trim()));

        CreateMap<UpdateLibraryBranchDto, LibraryBranch>()
            .ForMember(d => d.ContactNumber, o => o.MapFrom(s => (s.ContactNumber ?? "").Trim()))
            .ForMember(d => d.WorkingHours, o => o.MapFrom(s => (s.WorkingHours ?? "").Trim()));

        CreateMap<LibraryBranch, LibraryBranchDto>();
    }
}