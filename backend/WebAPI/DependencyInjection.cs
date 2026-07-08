using System.Text;
using Application.Common.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using WebAPI.Services;

namespace Microsoft.Extensions.DependencyInjection;

public static class DependencyInjection
{
    public static AuthenticationBuilder AddJwtBearerToken(this IServiceCollection services)
    {
        var configuration = services.BuildServiceProvider().GetService<IAppConfig>(); //?? throw new AppConfigNotFoundException();
        var jwtKey = configuration?.GetSetting("Jwt:Key") ?? string.Empty;
        var jwtIssuer = configuration?.GetSetting("Jwt:Issuer") ?? string.Empty;
        var jwtAudience = configuration?.GetSetting("Jwt:Audience") ?? string.Empty;
        var token = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidateLifetime = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
        return services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.RequireHttpsMetadata = false;
                options.SaveToken = true;
                options.TokenValidationParameters = token;
            });
    }
}