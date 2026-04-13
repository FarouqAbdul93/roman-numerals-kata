namespace RomanNumerals
{
    public class RomanNumeralConverter
    {
        public static string ConvertToRoman(int number)
        {
            int[] arabicNumerals = { 1000, 900, 500, 400, 100, 90, 50, 40, 10, 9, 5, 4, 1 };
            string[] romanNumerals = { "M", "CM", "D", "CD", "C", "XC", "L", "XL", "X", "IX", "V", "IV", "I" };

            string result = "";

            for (int i = 0; i < arabicNumerals.Length; i++)
            {
                while (number >= arabicNumerals[i])
                {
                    result += romanNumerals[i];
                    number -= arabicNumerals[i];
                }
            }
            return result;
        }

        public static int ConvertToArabic(string numeral)
        {
            var romanToArabic = new Dictionary<char, int>
            {
                {'I', 1},
                {'V', 5},
                {'X', 10},
                {'L', 50},
                {'C', 100},
                {'D', 500},
                {'M', 1000}
            };

            int result = 0;

            for (int i = 0; i < numeral.Length; i++)
            {
                if (i + 1 < numeral.Length && romanToArabic[numeral[i]] < romanToArabic[numeral[i + 1]])
                {
                    result -= romanToArabic[numeral[i]];
                }
                else
                {
                    result += romanToArabic[numeral[i]];
                }
            }
            return result;

        }
        
    }
}
