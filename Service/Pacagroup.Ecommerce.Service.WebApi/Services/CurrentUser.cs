using System.Security.Claims;
using Pacagroup.Ecommerce.Application.Interface.Presentation;
using Pacagroup.Ecommerce.Application.UseCases.Common.Constants;

namespace Pacagroup.Ecommerce.Service.WebApi.Services
{
    public class CurrentUser : ICurrentUser
    {

        private readonly IHttpContextAccessor _httpContextAccesor;

        public CurrentUser(IHttpContextAccessor httpContextAccesor)
        {
            _httpContextAccesor = httpContextAccesor;
        }

        public string? UserId =>
            _httpContextAccesor.HttpContext?.User?
                .FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? GlobalConstants.DefaultUserId;

        public string? UserName =>
            _httpContextAccesor.HttpContext?.User?
                .FindFirst(ClaimTypes.Name)?.Value
            ?? GlobalConstants.DefaultUserName;
    }
}