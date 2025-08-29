using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
using JwtMvcApp.Services;
using System.Linq;
using System;

public class TokenRefreshMiddleware
{
    private readonly RequestDelegate _next;

    public TokenRefreshMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, TokenService tokenService, UserService userService)
    {
        var token = context.Request.Cookies["jwt"];

        if (!string.IsNullOrEmpty(token))
        {
            var handler = new JwtSecurityTokenHandler();

            if (handler.CanReadToken(token))
            {
                var jwt = handler.ReadJwtToken(token);
                var exp = jwt.Claims.FirstOrDefault(c => c.Type == "exp")?.Value;
                var username = jwt.Claims.FirstOrDefault(c => c.Type == "unique_name")?.Value;

                if (exp != null && username != null)
                {
                    var expiration = DateTimeOffset.FromUnixTimeSeconds(long.Parse(exp));
                    var timeLeft = expiration - DateTimeOffset.UtcNow;

                    // ❌ Si ya expiró, redirige al login
                    if (expiration <= DateTimeOffset.UtcNow)
                    {
                        context.Response.Cookies.Delete("jwt");
                        context.Response.Redirect("/Account/Login");
                        return; // Evita continuar el pipeline
                    }

                    // ⏱️ Si le queda menos de 2 min, renueva
                    if (timeLeft < TimeSpan.FromMinutes(2))
                    {
                        var user = userService.GetByUsername(username);
                        if (user != null)
                        {
                            var newToken = tokenService.GenerateToken(user);

                            context.Response.Cookies.Append("jwt", newToken, new CookieOptions
                            {
                                HttpOnly = true,
                                Expires = DateTime.UtcNow.AddMinutes(1)
                            });
                        }
                    }
                }
            }
        }

        await _next(context);
    }
}
