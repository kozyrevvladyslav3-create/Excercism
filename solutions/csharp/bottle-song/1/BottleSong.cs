using System.Collections.Generic;

public static class BottleSong
{
    public static IEnumerable<string> Recite(int startBottles, int takeDown)
    {
        string[] countword = ["No", "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine", "Ten"];
        string[] multiplicatory = ["s", ""];
        string ending = "";
        string ending1 = "";
        string ending2 = "";
        var result = new List<string>();
        for (int i = startBottles; i > startBottles - takeDown; i--)
        {
            if (i == 1)
            {
                ending = multiplicatory[1];
            }
            else
            {
                ending = multiplicatory[0];
            }
            if (i - 1 == 1)
            {
                ending1 = multiplicatory[1];
            }
            else
            {
                ending1 = multiplicatory[0];
            }
            for (int j = 0; j < 2; j++)
            {
                result.Add($"{countword[i]} green bottle{ending} hanging on the wall,");
            }
            result.Add($"And if one green bottle should accidentally fall,");
            result.Add($"There'll be {countword[i - 1].ToLower()} green bottle{ending1} hanging on the wall.");
            if (i - 1 > startBottles - takeDown)
            {
                result.Add("");
            }
        }
        return result;
    }
}
