using AutoMapper;
using Pacagroup.Ecommerce.Application.Interface.UsesCases;
using Pacagroup.Ecommerce.Application.DTO;
using Pacagroup.Ecommerce.Domain.Entities;
using Pacagroup.Ecommerce.Transversal.Common;
using Pacagroup.Ecommerce.Application.Interface.Persistence;

namespace Pacagroup.Ecommerce.Application.UseCases.Customers;

public class CustomerApplication : ICustomerApplication
{

    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CustomerApplication(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    } 
    
    public async Task<Response<bool>> InsertAsync(CustomerDTO customersDto)
    {
        var response = new Response<bool>();

        var customer = _mapper.Map<Customer>(customersDto);
        response.Data = await _unitOfWork.Customers.InsertAsync(customer);
        if (response.Data)
        {
            response.IsSuccess = true;
            response.Message = "Registro Exitoso!!!";
        }



        return response;
    }

    public async Task<Response<bool>> UpdateAsync(CustomerDTO customersDto)
    {
        var response = new Response<bool>();

        var customer = _mapper.Map<Customer>(customersDto);
        response.Data = await _unitOfWork.Customers.UpdateAsync(customer);
        if (response.Data)
        {
            response.IsSuccess = true;
            response.Message = "Actualización Exitosa!!!";
        }
        else
        {
            response.IsSuccess = true;
            response.Message = $"Clientes { customersDto.CustomerId } no existe!!!";
        }


        return response;
    }

    public async Task<Response<bool>> DeleteAsync(string customerId)
    {
        var response = new Response<bool>();
           
        response.Data = await _unitOfWork.Customers.DeleteAsync(customerId);
        if (response.Data)
        {
            response.IsSuccess = true;
            response.Message = "Eliminación Exitosa!!!";
        }


        return response;
    }

    public async Task<Response<CustomerDTO>> GetAsync(string customerId)
    {
        var response = new Response<CustomerDTO>();

        var customer = await _unitOfWork.Customers.GetAsync(customerId);
        response.Data = _mapper.Map<CustomerDTO>(customer);
        if (response.Data != null)
        {
            response.IsSuccess = true;
            response.Message = "Consulta Exitosa!!!";
        }else
        {
            response.IsSuccess = true;
            response.Message = $"Cliente { customerId } no existe!!!";
        }


        return response;
    }

    public async Task<Response<IEnumerable<CustomerDTO>>> GetAllAsync()
    {
        var response = new Response<IEnumerable<CustomerDTO>>();

        var customers = await _unitOfWork.Customers.GetAllAsync();
        response.Data = _mapper.Map<IEnumerable<CustomerDTO>>(customers);
        if (response.Data != null)
        {
            response.IsSuccess = true;
            response.Message = "Consulta Exitosa!!!";
        }

        return response;
    }

    public async Task<ResponsePagination<IEnumerable<CustomerDTO>>> GetAllWithPaginationAsync(int pageNumber, int pageSize)
    {
        var response = new ResponsePagination<IEnumerable<CustomerDTO>>();

        var count = await _unitOfWork.Customers.CountAsync();
        var customers = await _unitOfWork.Customers.GetAllWithPaginationAsync(pageNumber, pageSize);
        response.Data = _mapper.Map<IEnumerable<CustomerDTO>>(customers);
        
        if(response.Data != null)
        {
            response.PageNumber = pageNumber;
            response.TotalPages = (int)Math.Ceiling(count / (double)pageSize);
            response.TotalCount = count;
            response.IsSuccess = true;
            response.Message = "Consulta exitosa";
        }

        return response;
    }
}
