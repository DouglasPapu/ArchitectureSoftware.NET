using AutoMapper;
using Pacagroup.Ecommerce.Application.DTO;
using Pacagroup.Ecommerce.Application.Interface.UsesCases;
using Pacagroup.Ecommerce.Domain.Entities;
using Pacagroup.Ecommerce.Transversal.Common;
using Pacagroup.Ecommerce.Application.Interface.Persistence;
using Microsoft.Extensions.Logging;

namespace Pacagroup.Ecommerce.Application.UseCases.Users
{
    public class AuthApplication : IAuthApplication
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IJwtService _jwtService;
        private readonly IMapper _mapper;

        private readonly ILogger<AuthApplication> _logger;

        public AuthApplication(IUnitOfWork unitOfWork, IJwtService jwtService, IMapper mapper, ILogger<AuthApplication> logger)
        {
            _unitOfWork = unitOfWork;
            _jwtService = jwtService;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<Response<TokenDTO>> SignInAsync(SignInDTO SignInDTO)
        {
            var response = new Response<TokenDTO>();
         
            var user = await _unitOfWork.Users.GetByEmailAsync(SignInDTO.Email);
            if (user == null)
            {
                response.Message = "Email no existe o no se encuentra registrado";
                _logger.LogError("Failed to validate email. Error: {message}", response.Message);
                return response;
            }

            var isValidPassword = await _unitOfWork.Users.CheckPasswordAsync(user, SignInDTO.Password);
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

        public async Task<Response<bool>> SignUpAsync(SignUpDTO SignUpDTO)
        {
            var response = new Response<bool>();

            var existingUser = await _unitOfWork.Users.GetByEmailAsync(SignUpDTO.Email);
            if (existingUser != null)
            {
                response.Message = "El usuario ya existe";
                return response;
            }

            var user = _mapper.Map<User>(SignUpDTO);
            response.Data = await _unitOfWork.Users.CreateUserAsync(user, SignUpDTO.Password);

            if (response.Data)
            {
                response.IsSuccess = true;
                response.Message = "Usuario creado exitosamente";
                }

            return response;
        }
    }
}
