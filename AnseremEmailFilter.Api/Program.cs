using AnseremEmailFilter.Core.Models;
using AnseremEmailFilter.Core.Services;

var builder = WebApplication.CreateBuilder(args);

// регистрирует сервис обработки писем
builder.Services.AddSingleton<EmailProcessingService>();

var app = builder.Build();

// принимает письмо, обрабатывает его и возвращает результат
app.MapPost("/api/emails/process", (Email email, EmailProcessingService service) =>
{
    service.Process(email);

    return Results.Ok(email);
});

app.Run();

public partial class Program { }