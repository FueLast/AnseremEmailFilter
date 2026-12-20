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
            Copy = "f.patit@business.com"
        };

        //Act выполнение действия
        var service = new EmailProcessingService();
        service.Process(email);

        //Assert проверка
        Assert.Equal(
            "f.patit@business.com; v.vladislavovich@alfa.com;",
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
            Copy = "v.vladislavovich@alfa.com"
        };

        var service = new EmailProcessingService();

        // Act
        service.Process(email);

        // Assert
        Assert.Equal("v.vladislavovich@alfa.com", email.Copy);
    }

    [Fact]
    public void Process_AlfaExceptionExists_DoesNotAddReplacementAddress()
    {
        var email = new Email
        {
            To = "s.sergeev@alfa.com",
            Copy = "f.patit@business.com"
        };

        var service = new EmailProcessingService();
        service.Process(email);

        Assert.Equal("f.patit@business.com", email.Copy);
    }

    [Fact]
    public void Process_AlfaExceptionExists_RemovesReplacementAddress()
    {
        var email = new Email
        {
            To = "s.sergeev@alfa.com",
            Copy = "f.patit@business.com;v.vladislavovich@alfa.com"
        };

        var service = new EmailProcessingService();
        service.Process(email);

        Assert.Equal("f.patit@business.com", email.Copy); 
    }
     

    [Fact]
    public void Process_TbankExceptionExists_DoesNotAddReplacementAddress()
    {
        var email = new Email
        {
            To = "i.ivanov@tbank.ru",
            Copy = "other@example.com"
        };

        var service = new EmailProcessingService();
        service.Process(email);

        Assert.Equal("other@example.com", email.Copy);
    }

    [Fact]
    public void Process_TbankExceptionExists_RemovesReplacementAddress()
    {
        var email = new Email
        {
            To = "i.ivanov@tbank.ru",
            Copy = "other@example.com;t.tbankovich@tbank.ru;v.veronickovna@tbank.ru"
        };

        var service = new EmailProcessingService();
        service.Process(email);

        Assert.Equal("other@example.com", email.Copy);
    }


    [Fact]
    public void Process_VtbDomainExists_AddsReplacementAddress()
    {
        var email = new Email
        {
            To = "user@vtb.ru",
            Copy = "other@example.com"
        };

        var service = new EmailProcessingService();
        service.Process(email);

        Assert.Equal(
            "other@example.com; a.aleksandrov@vtb.ru;",
            email.Copy
        );
    }

    [Fact]
    public void Process_VtbReplacementAlreadyExists_DoesNotAddDuplicate()
    {
        var email = new Email
        {
            To = "user@vtb.ru",
            Copy = "a.aleksandrov@vtb.ru"
        };

        var service = new EmailProcessingService();
        service.Process(email);

        Assert.Equal("a.aleksandrov@vtb.ru", email.Copy);
    }

    [Fact]
    public void Process_TbankDomainExistsInCopy_AddsReplacementAddresses()
    {
        // Arrange
        var email = new Email
        {
            To = "user@example.com",
            Copy = "employee@tbank.ru"
        };

        var service = new EmailProcessingService();

        // Act
        service.Process(email);

        // Assert
        Assert.Equal(
            "employee@tbank.ru; t.tbankovich@tbank.ru; v.veronickovna@tbank.ru;",
            email.Copy
        );
    }

    [Fact]
    public void Process_ReplacementAddressExistsInTo_DoesNotAddDuplicate()
    {
        // Arrange
        var email = new Email
        {
            To = "v.vladislavovich@alfa.com",
            Copy = "other@example.com"
        };

        var service = new EmailProcessingService();

        // Act
        service.Process(email);

        // Assert
        Assert.Equal("other@example.com", email.Copy);
    }

}