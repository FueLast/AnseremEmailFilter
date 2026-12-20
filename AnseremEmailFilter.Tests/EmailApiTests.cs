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

    [Fact]
    public async Task ProcessEmail_TbankExceptionExists_DoesNotAddReplacementAddresses()
    {
        // Arrange
        var email = new Email
        {
            To = "t.kogni@acl.com",
            Copy = "i.ivanov@tbank.ru"
        };

        // Act
        var response = await _client.PostAsJsonAsync(
            "/api/emails/process",
            email
        );

        var result = await response.Content.ReadFromJsonAsync<Email>();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(result);
        Assert.Equal("i.ivanov@tbank.ru", result.Copy);
    }

    [Fact]
    public async Task ProcessEmail_TbankExceptionExists_RemovesReplacementAddresses()
    {
        // Arrange
        var email = new Email
        {
            To = "t.kogni@acl.com; i.ivanov@tbank.ru;",
            Copy = "e.gras@tbank.ru; t.tbankovich@tbank.ru; v.veronickovna@tbank.ru;"
        };

        // Act
        var response = await _client.PostAsJsonAsync(
            "/api/emails/process",
            email
        );

        var result = await response.Content.ReadFromJsonAsync<Email>();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(result);
        Assert.Equal("e.gras@tbank.ru", result.Copy);
    }

    [Fact]
    public async Task ProcessEmail_NoTargetDomains_ReturnsOriginalCopy()
    {
        // Arrange
        var email = new Email
        {
            To = "z.xcy@email.com",
            Copy = "p.rivet@email.com"
        };

        // Act
        var response = await _client.PostAsJsonAsync(
            "/api/emails/process",
            email
        );

        var result = await response.Content.ReadFromJsonAsync<Email>();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(result);
        Assert.Equal("p.rivet@email.com", result.Copy);
    }
}