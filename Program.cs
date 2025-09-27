using BotDataBase.Controllers;
using NeoSimpleLogger;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Logging.ClearProviders();
builder.Services.AddSingleton<ILogger, NeoSimpleLogger.Logger>();
builder.Services.AddSingleton<QueryController>();
builder.Logging.AddProvider(new LoggerProvider());

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.Run();

