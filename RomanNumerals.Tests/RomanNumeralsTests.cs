using NUnit.Framework;
using Shouldly;

namespace RomanNumerals.Tests;

public class RomanNumeralsTests
{
    // convert from arabic numerals to roman numerals
    [Test]
    public void ShouldReturnI_WhenInputIs1()
    {
        var result = RomanNumeralConverter.ConvertToRoman(1);
        result.ShouldBe("I");
    }

    [Test]
    public void ShouldReturnII_WhenInputIs2()
    {
        var result = RomanNumeralConverter.ConvertToRoman(2);
        result.ShouldBe("II");
    }

    [Test]
    public void ShouldReturnIII_WhenInputIs3()
    {
        var result = RomanNumeralConverter.ConvertToRoman(3);
        result.ShouldBe("III");
    }

    [Test]
    public void ShouldReturnIV_WhenInputIs4()
    {
        var result = RomanNumeralConverter.ConvertToRoman(4);
        result.ShouldBe("IV");
    }
    [Test]
    public void ShouldReturnV_WhenInputIs5()
    {
        var result = RomanNumeralConverter.ConvertToRoman(5);
        result.ShouldBe("V");
    }


    [Test]
    public void ShouldReturnIX_WhenInputIs9()
    {
        var result = RomanNumeralConverter.ConvertToRoman(9);
        result.ShouldBe("IX");
    }

    [Test]
    public void ShouldReturnX_WhenInputIs10()
    {
        var result = RomanNumeralConverter.ConvertToRoman(10);
        result.ShouldBe("X");
    }

    [Test]
    public void ShouldReturnXL_WhenInputIs40()
    {
        var result = RomanNumeralConverter.ConvertToRoman(40);
        result.ShouldBe("XL");
    }

    [Test]
    public void ShouldReturnXLVII_WhenInputIs47()
    {
        var result = RomanNumeralConverter.ConvertToRoman(47);
        result.ShouldBe("XLVII");
    }

    [Test]
    public void ShouldReturnXC_WhenInputIs90()
    {
        var result = RomanNumeralConverter.ConvertToRoman(90);
        result.ShouldBe("XC");
    }

    [Test]
    public void ShouldReturnC_WhenInputIs100()
    {
        var result = RomanNumeralConverter.ConvertToRoman(100);
        result.ShouldBe("C");
    }

    [Test]
    public void ShouldReturnCD_WhenInputIs400()
    {
        var result = RomanNumeralConverter.ConvertToRoman(400);
        result.ShouldBe("CD");
    }

    [Test]
    public void ShouldReturnD_WhenInputIs500()
    {
        var result = RomanNumeralConverter.ConvertToRoman(500);
        result.ShouldBe("D");
    }

    [Test]
    public void ShouldReturnCM_WhenInputIs900()
    {
        var result = RomanNumeralConverter.ConvertToRoman(900);
        result.ShouldBe("CM");
    }

    [Test]
    public void ShouldReturnM_WhenInputIs1000()
    {
        var result = RomanNumeralConverter.ConvertToRoman(1000);
        result.ShouldBe("M");
    }

    [Test]
    public void ShouldReturnMMXXIV_WhenInputIs2024()
    {
        var result = RomanNumeralConverter.ConvertToRoman(2024);
        result.ShouldBe("MMXXIV");
    }

    [Test]
    public void ShouldReturnMMM_WhenInputIs3000()
    {
        var result = RomanNumeralConverter.ConvertToRoman(3000);
        result.ShouldBe("MMM");
    }



    // convert from roman numerals to arabic numerals
    [Test]
    public void ShouldReturn1_WhenInputIsI()
    {
        var result = RomanNumeralConverter.ConvertToArabic("I");
        result.ShouldBe(1);
    }

    [Test]
    public void ShouldReturn2_WhenInputIsII()
    {
        var result = RomanNumeralConverter.ConvertToArabic("II");
        result.ShouldBe(2);
    }

    [Test]
    public void ShouldReturn4_WhenInputIsIV()
    {
        var result = RomanNumeralConverter.ConvertToArabic("IV");
        result.ShouldBe(4);
    }

    [Test]
    public void ShouldReturn9_WhenInputIsIX()
    {
        var result = RomanNumeralConverter.ConvertToArabic("IX");
        result.ShouldBe(9);
    }

    [Test]
    public void ShouldReturn47_WhenInputIsXLVII()
    {
        var result = RomanNumeralConverter.ConvertToArabic("XLVII");
        result.ShouldBe(47);
    }

    [Test]
    public void ShouldReturn90_WhenInputIsXC()
    {
        var result = RomanNumeralConverter.ConvertToArabic("XC");
        result.ShouldBe(90);
    }

    [Test]
    public void ShouldReturn400_WhenInputIsCD()
    {
        var result = RomanNumeralConverter.ConvertToArabic("CD");
        result.ShouldBe(400);
    }

    [Test]
    public void ShouldReturn900_WhenInputIsCM()
    {
        var result = RomanNumeralConverter.ConvertToArabic("CM");
        result.ShouldBe(900);
    }

    [Test]
    public void ShouldReturn2024_WhenInputIsMMXXIV()
    {
        var result = RomanNumeralConverter.ConvertToArabic("MMXXIV");
        result.ShouldBe(2024);
    }

    [Test]
    public void ShouldReturn3000_WhenInputIsMMM()
    {
        var result = RomanNumeralConverter.ConvertToArabic("MMM");
        result.ShouldBe(3000);

    }
}
