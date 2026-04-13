using NUnit.Framework;
using Shouldly;

namespace RomanNumerals.Tests;

public class RomanNumeralsTests
{ 
    [Test]
    public void ShouldReturnI_WhenInputIs1()
    {
        var result = RomanNumeralConverter.ConvertToRoman(1);
        result.ShouldBe("I");
    }
}