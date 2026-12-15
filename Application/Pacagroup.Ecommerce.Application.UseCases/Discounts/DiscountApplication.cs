using System.Text.Json;
using AutoMapper;
using Pacagroup.Ecommerce.Application.DTO;
using Pacagroup.Ecommerce.Application.Interface.Infrastructure;
using Pacagroup.Ecommerce.Application.Interface.Persistence;
using Pacagroup.Ecommerce.Application.Interface.UsesCases;
using Pacagroup.Ecommerce.Application.Validator;
using Pacagroup.Ecommerce.Domain.Entities;
using Pacagroup.Ecommerce.Domain.Events;
using Pacagroup.Ecommerce.Transversal.Common;

namespace Pacagroup.Ecommerce.Application.UseCases.Discounts
{
    public class DiscountApplication : IDiscountApplication
    {

        private readonly IUnitOfWork _unitOfWork;

        private readonly IMapper _mapper;

        private readonly IEventBus _eventBus;

        private DiscountDTOValidator _discountDTOValidator;

        private INotification _notification;

        public DiscountApplication(IUnitOfWork unitOfWork, IMapper mapper, DiscountDTOValidator discountDTOValidator, IEventBus eventBus, INotification notification)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _discountDTOValidator = discountDTOValidator;
            _eventBus = eventBus;
            _notification = notification;
        }

        public async Task<Response<bool>> Create(DiscountDTO discountDTO, CancellationToken cancellationToken = default)
        {
            var response = new Response<bool>();

            try
            {

                var validation = await _discountDTOValidator.ValidateAsync(discountDTO, cancellationToken);

                if (!validation.IsValid)
                {
                    response.Message = "Errores de Validación";
                    response.Errors = validation.Errors;
                    return response;
                }

                var discount = _mapper.Map<Discount>(discountDTO);

                await _unitOfWork.Discounts.InsertAsync(discount);
                response.Data = await _unitOfWork.Save(cancellationToken) > 0;

                if (response.Data)
                {
                    response.IsSuccess = true;
                    response.Message = "Registro Exitoso!!!";

                    // * publish event *
                    var discountCreatedEvent = _mapper.Map<DiscountCreatedEvent>(discount);
                    _eventBus.Publish(discountCreatedEvent);

                    //send email
                    await _notification.SendMailAsync(response.Message, JsonSerializer.Serialize(discount), cancellationToken);

                }
                
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
                await _notification.SendMailAsync(response.Message, JsonSerializer.Serialize(response), cancellationToken);
            }

            return response;
        }

        public async Task<Response<bool>> Delete(int id, CancellationToken cancellationToken = default)
        {
            var response = new Response<bool>();
            try
            {
                await _unitOfWork.Discounts.DeleteAsync(id.ToString());
                response.Data = await _unitOfWork.Save(cancellationToken) > 0;

                if (response.Data)
                {
                    response.IsSuccess = true;
                    response.Message = "Eliminación Exitosa!!!";
                }

            }
            catch (System.Exception ex)
            {
                response.Message = ex.Message;
            }

            return response;
        }

        public async Task<Response<DiscountDTO>> Get(int id, CancellationToken cancellationToken = default)
        {
            var response = new Response<DiscountDTO>();

            try
            {
                var discount = await _unitOfWork.Discounts.GetAsync(id, cancellationToken);

                if(discount is null)
                {
                    response.IsSuccess = true;
                    response.Message = "Descuento no existe...";
                    return response;
                }

                response.Data = _mapper.Map<DiscountDTO>(discount);
                response.IsSuccess = true;
                response.Message = "Consulta Exitosa!!!";
            }
            catch (System.Exception ex)
            {
                response.Message = ex.Message;
            }
            
            return response;
        }

        public async Task<Response<List<DiscountDTO>>> GetAll(CancellationToken cancellationToken = default)
        {
            var response = new Response<List<DiscountDTO>>();

            try
            {

                var discounts = await _unitOfWork.Discounts.GetAllAsync(cancellationToken);
                response.Data = _mapper.Map<List<DiscountDTO>>(discounts);

                if(response.Data is not null)
                {
                    response.IsSuccess = true;
                    response.Message = "Consulta Exitosa!!!";
                    return response;
                }
                
            }
            catch (System.Exception ex)
            {
                response.Message = ex.Message;
            }

            return response;
        }

        public async Task<ResponsePagination<IEnumerable<DiscountDTO>>> GetAllWithPagination(int pageNumber, int pageSize)
        {
            var response = new ResponsePagination<IEnumerable<DiscountDTO>>();

            try
            {

                var count = await _unitOfWork.Discounts.CountAsync();
                var discounts = await _unitOfWork.Discounts.GetAllWithPaginationAsync(pageNumber, pageSize);
                response.Data = _mapper.Map<IEnumerable<DiscountDTO>>(discounts);
                
                if(response.Data != null)
                {
                    response.PageNumber = pageNumber;
                    response.TotalPages = (int)Math.Ceiling(count / (double)pageSize);
                    response.TotalCount = count;
                    response.IsSuccess = true;
                    response.Message = "Consulta exitosa";
                }
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
            }

            return response;
        }

        public async Task<Response<bool>> Update(DiscountDTO discountDTO, CancellationToken cancellationToken = default)
        {
            var response = new Response<bool>();

            try
            {

                var validation = await _discountDTOValidator.ValidateAsync(discountDTO, cancellationToken);

                if (!validation.IsValid)
                {
                    response.Message = "Errores de Validación";
                    response.Errors = validation.Errors;
                    return response;
                }

                var discount = _mapper.Map<Discount>(discountDTO);

                await _unitOfWork.Discounts.UpdateAsync(discount);
                response.Data = await _unitOfWork.Save(cancellationToken) > 0;

                if (response.Data)
                {
                    response.IsSuccess = true;
                    response.Message = "Actualización Exitoso!!!";
                }
                
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
            }

            return response;
        }
    }
}