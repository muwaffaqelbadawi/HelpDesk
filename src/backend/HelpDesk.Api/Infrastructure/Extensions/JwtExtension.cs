using System.IdentityModel.Tokens.Jwt;
using System.Text;
using HelpDesk.Infrastructure.Extensions;
using HelpDesk.Infrastructure.Middleware;
using HelpDesk.Infrastructure.Services.Jwt;
using HelpDesk.Infrastructure.Services.Permissions;
using HelpDesk.Shared.DataAccess.Readers;
using HelpDesk.Shared.DataAccess.Repositories;
using HelpDesk.Shared.Interfaces;
using HelpDesk.Shared.Responses;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace HelpDesk.Infrastructure.Extensions;

public static class JwtExtension
{
    public static WebApplicationBuilder AddJwtConfigs(
       this WebApplicationBuilder builder)
    {
        var jwtSection = builder.Configuration.GetSection("Jwt");

        builder.Services
            .AddOptions<JwtOptions>()
            .Bind(jwtSection)
            .ValidateOnStart();

        return builder;
    }

    public static WebApplicationBuilder AddJwtServices(
        this WebApplicationBuilder builder)
    {
        // Register RefreshTokenRepository as scoped
        builder.Services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();

        // Register RefreshTokenReader as scoped
        builder.Services.AddScoped<IRefreshTokenReader, RefreshTokenReader>();

        // Register the ClaimProvider as a scoped service
        builder.Services.AddScoped<IClaimProvider, ClaimProvider>();

        // Register the JwtProvider as a scoped service
        builder.Services.AddScoped<IJwtProvider, JwtProvider>();

        // Register the TokenIssuer as a scoped service
        builder.Services.AddScoped<ITokenIssuer, TokenIssuer>();

        // Register the RefreshTokenProvider as a scoped service
        builder.Services.AddScoped<IRefreshTokenProvider, RefreshTokenProvider>();

        // Register the JwtRevocationStore as a scoped service
        builder.Services.AddScoped<IJwtRevocationStore, JwtRevocationStore>();

        return builder;
    }

    public static WebApplicationBuilder AddJwtOptions(
        this WebApplicationBuilder builder)
    {
        var jwtSection = builder.Configuration.GetSection("Jwt");

        var jwtOptions = jwtSection.Get<JwtOptions>()
            ?? throw new InvalidOperationException(
                "JWT options are not configured." +
                "Expected configuration section 'Jwt'.");

        builder.Services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,

                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtOptions.Issuer,
                    ValidAudience = jwtOptions.Audience,

                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(jwtOptions.Key)),

                    ClockSkew = TimeSpan.Zero
                };

                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        context.Token = context.Request.Cookies["access_token"];

                        return Task.CompletedTask;
                    },

                    OnTokenValidated = async context =>
                    {
                        var jti = context.Principal?
                            .FindFirst(JwtRegisteredClaimNames.Jti)?
                            .Value;

                        if (!Guid.TryParse(jti, out var jwtId))
                        {
                            context.Fail("JWT is missing a valid jti claim.");
                            return;
                        }

                        var revocationStore = context.HttpContext
                            .RequestServices
                            .GetRequiredService<IJwtRevocationStore>();

                        if (await revocationStore.IsRevokedAsync(
                            jwtId,
                            context.HttpContext.RequestAborted))
                        {
                            context.Fail("JWT has been revoked.");
                        }
                    },

                    OnChallenge = async context =>
                    {
                        context.HandleResponse();

                        context.Response.StatusCode =
                            StatusCodes.Status401Unauthorized;

                        context.Response.Headers.WWWAuthenticate = "Bearer";

                        await context.Response.WriteAsJsonAsync(
                            new ProblemDetails
                            {
                                Type = $"{context.Request.Scheme}://{context.Request.Host}/errors/authentication",
                                Title = nameof(context.AuthenticateFailure),
                                Status = context.Response.StatusCode,
                                Detail = ApiMessages.AuthenticationRequired,
                                Instance = context.Request.Path,
                                Extensions =
                                {
                                    ["traceId"] = context.HttpContext.TraceIdentifier,
                                }
                            }
                        );
                    }
                };
            });

        return builder;
    }

    public static WebApplicationBuilder AddAuthorizationServices(
        this WebApplicationBuilder builder)
    {
        // Register Authorization services
        builder.Services.AddAuthorization();

        // Register the PermissionHandler as a Scoped service
        builder.Services.AddScoped<IAuthorizationHandler, PermissionHandler>();

        // Register the PermissionPolicyProvider as a Singleton service
        builder.Services.AddSingleton<IAuthorizationPolicyProvider, PermissionPolicyProvider>();

        // Register the AuthorizationMiddlewareResultHandler as a Singleton service
        builder.Services.AddSingleton<IAuthorizationMiddlewareResultHandler, ApiAuthorizationMiddlewareResultHandler>();

        // Register the PermissionService as a scoped service
        builder.Services.AddScoped<IPermissionService, PermissionService>();

        return builder;
    }

    public static WebApplicationBuilder AddJwt(
        this WebApplicationBuilder builder)
    {
        builder
            .AddJwtConfigs()
            .AddJwtServices()
            .AddJwtOptions()
            .AddAuthorizationServices();

        return builder;
    }
}
