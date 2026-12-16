
using AutoMapper;
using Pacagroup.Ecommerce.Domain.Entities;
using Pacagroup.Ecommerce.Application.DTO;
using Pacagroup.Ecommerce.Domain.Events;
using Pacagroup.Ecommerce.Application.UseCases.Customers.Commands.CreateCustomerCommand;
using Pacagroup.Ecommerce.Application.UseCases.Customers.Commands.UpdateCustomerCommand;


namespace Pacagroup.Ecommerce.Application.UseCases.Common.Mappings
{
    public class MappingsProfile : Profile
    {
        
        public MappingsProfile()
        {
            CreateMap<Customer, CustomerDTO>().ReverseMap();
            CreateMap<User, SignUpDTO>()
            .ForMember(destination => destination.FirstName, source => source.MapFrom(src => src.firstName))
            .ForMember(destination => destination.LastName, source => source.MapFrom(src => src.lastName))
            .ForMember(destination => destination.Email, source => source.MapFrom(src => src.email))
            .ForMember(destination => destination.Password, source => source.MapFrom(src => src.passwordHash))
            .ReverseMap();
            CreateMap<Category, CategoryDTO>().ReverseMap();
            CreateMap<Discount, DiscountDTO>().ReverseMap();
            CreateMap<Discount, DiscountCreatedEvent>().ReverseMap();
            CreateMap<Discount, DiscountUpdatedEvent>().ReverseMap();

            CreateMap<Customer, CreateCustomerCommand>().ReverseMap();
            CreateMap<Customer, UpdateCustomerCommand>().ReverseMap(); 


            
            //CreateMap<Customer, CustomerDto>().ReverseMap()
            //.ForMember(destination => destination.CustomerId, source => source.MapFrom(src => src.CustomerId))
            //.ForMember(destination => destination.CompanyName, source => source.MapFrom(src => src.CompanyName))
            //.ForMember(destination => destination.ContactName, source => source.MapFrom(src => src.ContactName))
            //.ForMember(destination => destination.ContactTitle, source => source.MapFrom(src => src.ContactTitle))
            //.ForMember(destination => destination.Address, source => source.MapFrom(src => src.Address))
            //.ForMember(destination => destination.City, source => source.MapFrom(src => src.City))
            //.ForMember(destination => destination.Region, source => source.MapFrom(src => src.Region))
            //.ForMember(destination => destination.PostalCode, source => source.MapFrom(src => src.PostalCode))
            //.ForMember(destination => destination.Country, source => source.MapFrom(src => src.Country))
            //.ForMember(destination => destination.Phone, source => source.MapFrom(src => src.Phone))
            //.ForMember(destination => destination.Fax, source => source.MapFrom(src => src.Fax)).ReverseMap();
        }

    }
}