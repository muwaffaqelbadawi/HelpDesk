using HelpDesk.Infrastructure.Database.Identity.Auth.Entities;
using HelpDesk.Infrastructure.HttpContexts;
using HelpDesk.Infrastructure.Services.ChangePassword;
using HelpDesk.Infrastructure.Services.ResetPassword;
using HelpDesk.Infrastructure.Services.Security;
using HelpDesk.Shared.DataAccess.Readers;
using HelpDesk.Shared.DataAccess.Repositories;
using HelpDesk.Shared.IdentityBuilders;
using HelpDesk.Shared.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace HelpDesk.Infrastructure.Extensions;

public static class AuthenticationServicesExtension
{
    public static WebApplicationBuilder AddAuthentication(
        this WebApplicationBuilder builder)
    {
        // Register HttpContextAccessor
        builder.Services.AddHttpContextAccessor();

        // Register the UserContext as a scoped service
        builder.Services.AddScoped<IUserContext, UserContext>();

        // Register the RolesReader as a scoped service
        builder.Services.AddScoped<IRolesReader, RolesReader>();

        // Register the RoleRepository as a scoped service
        builder.Services.AddScoped<IRolesRepository, RolesRepository>();

        // Register the ModulesReader as a scoped service
        builder.Services.AddScoped<IModulesReader, ModulesReader>();

        // Register the ModuleRepository as a scoped service
        builder.Services.AddScoped<IModulesRepository, ModulesRepository>();

        // Register the PermissionReader as a scoped service
        builder.Services.AddScoped<IPermissionsReader, PermissionsReader>();

        // Register the PermissionRepository as a scoped service
        builder.Services.AddScoped<IPermissionsRepository, PermissionsRepository>();

        // Register the UserIdentityFilter as a scoped service
        builder.Services.AddScoped<IdentityFilter>();

        // Register the IdentityResolver as a scoped service
        builder.Services.AddScoped<IIdentityResolver, IdentityResolver>();

        // Register the PasswordHasher as a scoped service
        builder.Services.AddScoped<IPasswordHasher<ApplicationUser>, PasswordHasher<ApplicationUser>>();

        // Register the TemporaryPasswordGenerator as a singleton service
        builder.Services.AddSingleton<ITemporaryPasswordGenerator, TemporaryPasswordGenerator>();

        // Register ResetPasswordPolicy as scoped service
        builder.Services.AddScoped<IResetPasswordPolicy, ResetPasswordPolicy>();

        // Register ResetPasswordState as scoped service
        builder.Services.AddScoped<IResetPasswordState, ResetPasswordState>();

        // Register ResetPasswordService as scoped service
        builder.Services.AddScoped<IResetPasswordService, ResetPasswordService>();

        // Register ChangePasswordService as scoped service
        builder.Services.AddScoped<IChangePasswordService, ChangePasswordService>();

        // Register ResetPasswordLinkService as scoped service
        builder.Services.AddScoped<IResetPasswordLinkService, ResetPasswordLinkService>();

        // Register ChangePasswordLinkService as scoped service
        builder.Services.AddScoped<IChangePasswordLinkService, ChangePasswordLinkService>();

        // Register ChangePasswordLinkExpirationService as scoped service
        builder.Services.AddScoped<IChangePasswordLinkExpirationService, ChangePasswordLinkExpirationService>();

        return builder;
    }
}
