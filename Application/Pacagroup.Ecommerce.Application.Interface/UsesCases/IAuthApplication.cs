using Pacagroup.Ecommerce.Application.DTO;
using Pacagroup.Ecommerce.Transversal.Common;

namespace Pacagroup.Ecommerce.Application.Interface.UsesCases
{
    public interface IAuthApplication
    {
        Task<Response<bool>> SignUpAsync(SignUpDTO signUpDto);
        Task<Response<TokenDTO>> SignInAsync(SignInDTO signInDto);
    }
}
