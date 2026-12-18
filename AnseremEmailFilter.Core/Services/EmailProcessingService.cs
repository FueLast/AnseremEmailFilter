using AnseremEmailFilter.Core.Models;

namespace AnseremEmailFilter.Core.Services;

public class EmailProcessingService
{
    // хранит правила обработки для каждого домена
    private class DomainRule
    {
        public string Domain { get; set; }
        public string[] Exceptions { get; set; }
        public string[] Replacements { get; set; }

        // создает правило с доменом, исключениями и адресами для подстановки
        public DomainRule(string domain, string[] exceptions, string[] replacements)
        {
            Domain = domain;
            Exceptions = exceptions;
            Replacements = replacements;
        }
    }

    // содержит все правила обработки почтовых доменов
    private static readonly DomainRule[] Rules =
    [
        new DomainRule(
            "alfa.com",
            ["s.sergeev@alfa.com", "a.andreev@alfa.com"],
            ["v.vladislavovich@alfa.com"]
        ),
        new DomainRule(
            "tbank.ru",
            ["i.ivanov@tbank.ru"],
            ["t.tbankovich@tbank.ru", "v.veronickovna@tbank.ru"]
        ),
        new DomainRule(
            "vtb.ru",
            [],
            ["a.aleksandrov@vtb.ru"]
        )
    ];

    public void Process(Email email)
    {
        // разделяет адреса из полей To и Copy на отдельные элементы
        var toAddresses = ParseAddresses(email.To);
        var copyAddresses = ParseAddresses(email.Copy);

        // последовательно проверяет правила для каждого домена
        foreach (var rule in Rules)
        {
            // проверяет наличие адреса-исключения в полях To или Copy
            bool hasException = rule.Exceptions.Any(exception =>
                toAddresses.Contains(exception, StringComparer.OrdinalIgnoreCase) ||
                copyAddresses.Contains(exception, StringComparer.OrdinalIgnoreCase)
            );

            if (hasException)
            {
                // удаляет из Copy адреса подстановки, если найдено исключение
                copyAddresses.RemoveAll(address =>
                    rule.Replacements.Contains(address, StringComparer.OrdinalIgnoreCase)
                );

                continue;
            }

            // проверяет наличие адреса с нужным доменом в To или Copy
            bool hasDomainAddress = toAddresses
                .Concat(copyAddresses)
                .Any(address => address.EndsWith(
                    "@" + rule.Domain,
                    StringComparison.OrdinalIgnoreCase
                ));

            if (!hasDomainAddress)
                continue;

            // перебирает адреса, которые нужно добавить в Copy
            foreach (var replacement in rule.Replacements)
            {
                // проверяет, существует ли адрес подстановки в To или Copy
                bool alreadyExists =
                    toAddresses.Contains(replacement, StringComparer.OrdinalIgnoreCase) ||
                    copyAddresses.Contains(replacement, StringComparer.OrdinalIgnoreCase);

                // добавляет адрес, только если его еще нет
                if (!alreadyExists)
                    copyAddresses.Add(replacement);
            }
        }

        // записывает обработанный список адресов обратно в Copy
        email.Copy = FormatAddresses(copyAddresses);
    }

    // разделяет строку с адресами по точке с запятой и удаляет лишние пробелы
    private static List<string> ParseAddresses(string addresses)
    {
        return addresses
            .Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .ToList();
    }

    // собирает список адресов обратно в строку
    private static string FormatAddresses(List<string> addresses)
    {
        // возвращает пустую строку, если адресов нет
        if (addresses.Count == 0)
            return string.Empty;

        // возвращает один адрес без завершающей точки с запятой
        if (addresses.Count == 1)
            return addresses[0];

        // объединяет несколько адресов через точку с запятой
        return string.Join("; ", addresses) + ";";
    }
}