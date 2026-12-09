using System;
using System.Runtime.CompilerServices;
using FluentValidation;
using Pacagroup.Ecommerce.Application.DTO;

namespace Pacagroup.Ecommerce.Application.Validator;

public class UserDTOValidator : AbstractValidator<UserDTO>
{

    public UserDTOValidator()
    {
        RuleFor(u => u.UserName).NotNull().NotEmpty();
        RuleFor(u => u.Password).NotNull().NotEmpty();

    }


}
