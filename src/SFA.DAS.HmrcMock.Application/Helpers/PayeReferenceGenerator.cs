using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace SFA.DAS.HmrcMock.Application.Helpers;

[ExcludeFromCodeCoverage]
public static class PayeReferenceGenerator
{
    private static readonly Random Random = new();

    public static string Generate()
    {
        return $"{TaxOfficeNumber()}/{EmployerReference()}";
    }

    private static string TaxOfficeNumber()
    {
        return Random.Next(100, 1000).ToString();
    }

    private static string EmployerReference()
    {
        return RandomUppercaseLetters(Random.Next(1, 4)) + RandomDigits(Random.Next(4, 7));
    }

    private static string RandomUppercaseLetters(int count)
    {
        var letters = new StringBuilder();
        for (var i = 0; i < count; i++)
        {
            letters.Append((char)Random.Next('A', 'Z' + 1));
        }

        return letters.ToString();
    }

    private static string RandomDigits(int count)
    {
        var digits = new StringBuilder();
        for (var i = 0; i < count; i++)
        {
            digits.Append(Random.Next(0, 10));
        }

        return digits.ToString();
    }
}
