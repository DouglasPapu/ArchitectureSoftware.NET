using System.Text.Json;
using AutoMapper;
using Pacagroup.Ecommerce.Application.DTO;
using Pacagroup.Ecommerce.Application.Interface.Infrastructure;
using Pacagroup.Ecommerce.Application.Interface.Persistence;
using Pacagroup.Ecommerce.Application.Interface.UsesCases;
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

        private readonly INotification _notification;

        private readonly IServiceBusService _serviceBusService;

        public DiscountApplication(IUnitOfWork unitOfWork, IMapper mapper, IEventBus eventBus, IServiceBusService serviceBusService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _eventBus = eventBus;
            _serviceBusService = serviceBusService;
            //_notification = notification;
        }

        public async Task<Response<bool>> Create(DiscountDTO discountDTO, CancellationToken cancellationToken = default)
        {
            var response = new Response<bool>();

            var discount = _mapper.Map<Discount>(discountDTO);

            await _unitOfWork.Discounts.InsertAsync(discount);
            response.Data = await _unitOfWork.Save(cancellationToken) > 0;

            if (response.Data)
            {
                response.IsSuccess = true;
                response.Message = "Registro Exitoso!!!";

                var discountCreatedEvent = _mapper.Map<DiscountCreatedEvent>(discount);

                // * publish event using RABBITMQ*
                _eventBus.Publish(discountCreatedEvent);

                /* publicamos el evento en Azure Service Bus*/
                await _serviceBusService.SendMessageAsync("discount-created-event", discountCreatedEvent);

                //send email
               // await _notification.SendMailAsync(response.Message, JsonSerializer.Serialize(discount), cancellationToken);

            }
                

            return response;
        }

        public async Task<Response<bool>> Delete(int id, CancellationToken cancellationToken = default)
        {
            var response = new Response<bool>();
            await _unitOfWork.Discounts.DeleteAsync(id.ToString());
            response.Data = await _unitOfWork.Save(cancellationToken) > 0;

            if (response.Data)
            {
                response.IsSuccess = true;
                response.Message = "Eliminación Exitosa!!!";

                var discountDeletedEvent = new DiscountDeletedEvent { Id = id };

                // * publish event using RABBITMQ*
                _eventBus.Publish(discountDeletedEvent);

                /* publicamos el evento en Azure Service Bus*/
                await _serviceBusService.SendMessageAsync("discount-deleted-event", discountDeletedEvent);
            }

            return response;
        }

        public async Task<Response<DiscountDTO>> Get(int id, CancellationToken cancellationToken = default)
        {
            var response = new Response<DiscountDTO>();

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
            
            return response;
        }

        public async Task<Response<List<DiscountDTO>>> GetAll(CancellationToken cancellationToken = default)
        {
            var response = new Response<List<DiscountDTO>>();

            var discounts = await _unitOfWork.Discounts.GetAllAsync(cancellationToken);
            response.Data = _mapper.Map<List<DiscountDTO>>(discounts);

            if(response.Data is not null)
            {
                response.IsSuccess = true;
                response.Message = "Consulta Exitosa!!!";
                return response;
            }

            return response;
        }

        public async Task<ResponsePagination<IEnumerable<DiscountDTO>>> GetAllWithPagination(int pageNumber, int pageSize)
        {
            var response = new ResponsePagination<IEnumerable<DiscountDTO>>();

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

            return response;
        }

        public async Task<Response<bool>> Update(DiscountDTO discountDTO, CancellationToken cancellationToken = default)
        {
            var response = new Response<bool>();

            var discount = _mapper.Map<Discount>(discountDTO);

            await _unitOfWork.Discounts.UpdateAsync(discount);
            response.Data = await _unitOfWork.Save(cancellationToken) > 0;

            if (response.Data)
            {
                response.IsSuccess = true;
                response.Message = "Actualización Exitoso!!!";

                 var discountUpdatedEvent = _mapper.Map<DiscountCreatedEvent>(discount);

                // * publish event using RABBITMQ*
                _eventBus.Publish(discountUpdatedEvent);

                /* publicamos el evento en Azure Service Bus*/
                await _serviceBusService.SendMessageAsync("discount-updated-event", discountUpdatedEvent);
            }

            return response;
        }
    }
}