using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Collections.Concurrent;
 

namespace Resume.Presentation.Api.Authentication
{
    
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class AuthorizePermission : Attribute, IAsyncAuthorizationFilter
    {
        private readonly string[] _roles;

      
        private static readonly ConcurrentDictionary<string, (string RoleName, DateTime ExpireAt)> _tokens
            = new ConcurrentDictionary<string, (string RoleName, DateTime ExpireAt)>();

       
        public AuthorizePermission(params string[] roles)
        {
            _roles = roles;
        }
 
        public static void AddToken(string tokenValue, string roleName, DateTime expireAt)
        {
            _tokens[tokenValue] = (roleName, expireAt);
        }

        public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            var headers = context.HttpContext.Request.Headers;

            if (!headers.ContainsKey("Authorization"))
            {
                context.Result = UnauthorizedResult();
                return;
            }

            var tokenHeader = headers["Authorization"].ToString().Split(' ');
            if (tokenHeader.Length != 2)
            {
                context.Result = UnauthorizedResult();
                return;
            }

            var tokenValue = tokenHeader[1];

            if (!_tokens.TryGetValue(tokenValue, out var tokenData))
            {
                context.Result = UnauthorizedResult();
                return;
            }

           
            if (DateTime.UtcNow > tokenData.ExpireAt)
            {
                _tokens.TryRemove(tokenValue, out _);
                context.Result = UnauthorizedResult();
                return;
            }

            
            if (_roles.Length > 0 && !_roles.Contains(tokenData.RoleName))
            {
                context.Result = UnauthorizedResult();
                return;
            }

            // توکن معتبر و نقش درست
            context.HttpContext.Items["RoleName"] = tokenData.RoleName;

            await Task.CompletedTask;
        }

        private JsonResult UnauthorizedResult() =>
            new JsonResult(new { Status = 401, Message = "Unauthorized" }) { StatusCode = 401 };
    }
}
