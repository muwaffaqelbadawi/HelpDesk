using System.Text.Json.Serialization;
using HelpDesk.Infrastructure.Extensions;
using HelpDesk.Shared.Responses;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace HelpDesk.Infrastructure.Extensions;

public static class ControllerExtensions
{
    public static WebApplicationBuilder AddControllers(
        this WebApplicationBuilder builder)
    {
        builder.Services
            .AddControllers()
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.Converters.Add(
                    new JsonStringEnumConverter());
            });

        // Register the ApiProblemDetailsFactory as a transient service
        builder.Services.AddTransient<ProblemDetailsFactory, ApiProblemDetailsFactory>();

        return builder;
    }
}
