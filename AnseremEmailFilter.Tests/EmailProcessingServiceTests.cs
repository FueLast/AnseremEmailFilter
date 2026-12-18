using AnseremEmailFilter.Core.Models;
using AnseremEmailFilter.Core.Services;

namespace AnseremEmailFilter.Tests;

public class EmailProcessingServiceTests
{
    [Fact]
    public void Process_AlfaDomainExists_AddsReplacementAddress()
    {

        //Arrange подготовка письма
        var email = new Email
        {
            To = "w.petrov@alfa.com",
            Copy = "f.patit@business.com;"
        };

        //Act выполнение действия
        var service = new EmailProcessingService();
        service.Process(email);

        //Assert проверка
        Assert.Equal(
            "f.patit@business.com;v.vladislavovich@alfa.com;",
            email.Copy
        );
    }

    [Fact]
    public void Process_ReplacementAddressAlreadyExists_DoesNotAddDuplicate()
    {
        // Arrange
        var email = new Email
        {
            To = "w.petrov@alfa.com",
            Copy = "v.vladislavovich@alfa.com;"
        };

        var service = new EmailProcessingService();

        // Act
        service.Process(email);

        // Assert
        Assert.Equal("v.vladislavovich@alfa.com;", email.Copy);
    }

    [Fact]
    public void Process_AlfaExceptionExists_DoesNotAddReplacementAddress()
    {
        var email = new Email
        {
            To = "s.sergeev@alfa.com",
            Copy = "f.patit@business.com;"
        };

        var service = new EmailProcessingService();
        service.Process(email);

        Assert.Equal("f.patit@business.com;", email.Copy);
    }

    [Fact]
    public void Process_AlfaExceptionExists_RemovesReplacementAddress()
    {
        var email = new Email
        {
            To = "s.sergeev@alfa.com",
            Copy = "f.patit@business.com;v.vladislavovich@alfa.com;"
        };

        var service = new EmailProcessingService();
        service.Process(email);

        Assert.Equal("f.patit@business.com;", email.Copy);

    }
}