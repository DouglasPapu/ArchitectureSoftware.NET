using AutoMapper;
using MediatR;
using Pacagroup.Ecommerce.Application.DTO;
using Pacagroup.Ecommerce.Application.Interface.Persistence;
using Pacagroup.Ecommerce.Transversal.Common;
using Pacagroup.Ecommerce.Transversal.Logging;

namespace Pacagroup.Ecommerce.Application.UseCases.Users.Commands.CreateUserTokenCommand
{
    public class CreateUserTokenHandler : IRequestHandler<CreateUserTokenCommand, Response<TokenDTO>>
    {
        private readonly IUnitOfWork _unitOfWork;

        private readonly IMapper _mapper;

        private readonly IAppLogger<AuthApplication> _logger;

        private readonly IJwtService _jwtService;

        public CreateUserTokenHandler(IUnitOfWork unitOfWork, IMapper mapper, IAppLogger<AuthApplication> logger, IJwtService jwtService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
            _jwtService = jwtService;
        }

        public async Task<Response<TokenDTO>> Handle(CreateUserTokenCommand request, CancellationToken cancellationToken)
        {
             var response = new Response<TokenDTO>();

            var user = await _unitOfWork.Users.GetByEmailAsync(request.Email);
            if (user == null)
            {
                response.Message = "Email no existe o no se encuentra registrado";
                _logger.LogError("Failed to validate email. Error: {message}", response.Message);
                return response;
            }

            var isValidPassword = await _unitOfWork.Users.CheckPasswordAsync(user, request.Password);
            if (!isValidPassword)
            {
                response.Message = "Credenciales inválidas";
                return response;
            }

            var token = _jwtService.GenerateToken(user);
            response.Data = new TokenDTO
            {
                AccessToken = token,
                ExpiresIn = 3600
            };

                response.IsSuccess = true;
                response.Message = "Autenticación exitosa";

            return response;
        }
    }
}