public static class RomanNumeralExtension
{
    public static string ToRoman(this int value)
    {
        string result = "";
        int[] numbers = [1000, 900, 500, 400, 100, 90, 50, 40, 10, 9, 5, 4, 1];
        string[] letters = ["M", "CM", "D", "CD", "C", "XC", "L", "XL", "X", "IX", "V", "IV", "I"];
        for (int i = 0; value != 0;i++)
        {
            while (value >= numbers[i])
            {
                value = value - numbers[i];
                result = result + letters[i];
            }
        }
        return result;
    }
}