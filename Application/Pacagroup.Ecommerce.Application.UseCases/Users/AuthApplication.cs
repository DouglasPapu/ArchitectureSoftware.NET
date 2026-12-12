using AutoMapper;
using Pacagroup.Ecommerce.Application.DTO;
using Pacagroup.Ecommerce.Application.Interface.UsesCases;
using Pacagroup.Ecommerce.Domain.Entities;
using Pacagroup.Ecommerce.Transversal.Common;
using Pacagroup.Ecommerce.Transversal.Logging;
using Pacagroup.Ecommerce.Application.Validator;

using Serilog;
using Pacagroup.Ecommerce.Application.Interface.Persistence;

namespace Pacagroup.Ecommerce.Application.UseCases.Users
{
    public class AuthApplication : IAuthApplication
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IJwtService _jwtService;
        private readonly IMapper _mapper;

        private readonly IAppLogger<AuthApplication> _logger;

        private readonly UserDTOValidator _userDTOValidator;

        public AuthApplication(IUnitOfWork unitOfWork, IJwtService jwtService, IMapper mapper, IAppLogger<AuthApplication> logger, UserDTOValidator userDTOValidator)
        {
            _unitOfWork = unitOfWork;
            _jwtService = jwtService;
            _mapper = mapper;
            _logger = logger;
            _userDTOValidator = userDTOValidator;
        }

        public async Task<Response<TokenDTO>> SignInAsync(SignInDTO SignInDTO)
        {
            var response = new Response<TokenDTO>();
            var validation = _userDTOValidator.Validate(new UserDTO() { UserName = SignInDTO.Email,  Password = SignInDTO.Password } );

            if (!validation.IsValid)
            {
                response.Message = "Errores de Validación";
                response.Errors = validation.Errors;
                return response;
            }

            try
            {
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
            }
            catch (Exception e)
            {
                response.Message = e.Message;
            }

            return response;
        }

        public async Task<Response<bool>> SignUpAsync(SignUpDTO SignUpDTO)
        {
            var response = new Response<bool>();
            try
            {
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
            }
            catch (Exception e)
            {
                response.Message = e.Message;
            }

            return response;
        }
    }
}
