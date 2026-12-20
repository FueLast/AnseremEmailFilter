using System.Net;
using System.Net.Http.Json;
using AnseremEmailFilter.Core.Models;
using Microsoft.AspNetCore.Mvc.Testing;

namespace AnseremEmailFilter.Tests;

public class EmailApiTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    // создает тестовый клиент для обращения к API
    public EmailApiTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task ProcessEmail_ValidEmail_ReturnsProcessedEmail()
    {
        // Arrange подготовка письма
        var email = new Email
        {
            From = "sender@example.com",
            To = "user@alfa.com",
            Copy = "other@example.com",
            BlindCopy = "",
            Title = "Test email",
            Body = "Testing email processing"
        }; 

        // Act отправка HTTP-запроса
        var response = await _client.PostAsJsonAsync(
            "/api/emails/process",
            email
        );

        // получение обработанного письма из ответа
        var result = await response.Content.ReadFromJsonAsync<Email>();

        // Assert проверка результата
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(result);

        Assert.Equal(
            "other@example.com; v.vladislavovich@alfa.com;",
            result.Copy
        );
    }
}