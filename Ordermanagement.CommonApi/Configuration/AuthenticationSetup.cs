using System.Text;
using BabyShop.CommonApi.Authorization;
using BabyShop.Domain.Enums;
using BabyShop.Domain.Settings;
using BabyShop.Domain.Utils;
using BabyShop.Domain.Utils.Services;
using BabyShop.Infrastructure.Security;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace BabyShop.CommonApi.Configuration;

public static class AuthenticationSetup
{
    private const int MinKeyLength = 32;

    /// <summary>
    /// JWT bearer authentication plus the authorization policies. Every endpoint needs a logged in user
    /// unless it is marked AllowAnonymous
    /// </summary>
    public static IServiceCollection AddBabyShopAuthentication(this IServiceCollection services, IConfiguration configuration)
    {
        var section = configuration.GetSection(JwtSettings.SectionName);
        var settings = section.Get<JwtSettings>() ?? throw new InvalidOperationException("The 'Jwt' section is missing in appsettings.");

        if (string.IsNullOrEmpty(settings.Key) || Encoding.UTF8.GetByteCount(settings.Key) < MinKeyLength)
            throw new InvalidOperationException(
                $"Jwt:Key must have at least {MinKeyLength} characters. Set it with 'dotnet user-secrets' locally or the Jwt__Key environment variable.");

        services.Configure<JwtSettings>(section);
        services.AddSingleton<ITokenService, JwtTokenService>();

        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.MapInboundClaims = false;

                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = settings.Issuer,
                    ValidateAudience = true,
                    ValidAudience = settings.Audience,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.Key)),
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromMinutes(1),
                    NameClaimType = JwtRegisteredClaimNames.Email,
                    RoleClaimType = "role"
                };

                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        if (string.IsNullOrEmpty(context.Token)
                            && context.Request.Cookies.TryGetValue("access_token", out var token))
                        {
                            context.Token = token;
                        }
                        return Task.CompletedTask;
                    }
                };
            });


        services.AddAuthorizationBuilder()
            .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build())
            .AddPolicy(Policies.Staff, policy => policy.RequireRole(nameof(UserRole.Staff), nameof(UserRole.Admin)))
            .AddPolicy(Policies.Admin, policy => policy.RequireRole(nameof(UserRole.Admin)))
            .AddPolicy(Policies.ShopTeam, policy => policy
                .RequireRole(nameof(UserRole.Staff), nameof(UserRole.Admin))
                .RequireAssertion(context => !context.User.HasClaim(claim => claim.Type == AppClaims.SupplierId)));

        return services;
    }
}
