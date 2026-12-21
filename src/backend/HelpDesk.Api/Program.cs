using HelpDesk.Infrastructure.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder
    .AddForwardedHeaders()
    .AddApplicationServices();

var app = builder.Build();

await app.InitializeDatabaseAsync(CancellationToken.None);

app.UseApplication();

app.Run();
