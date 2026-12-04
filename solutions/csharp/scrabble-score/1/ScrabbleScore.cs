public static class ScrabbleScore
{
    public static int Score(string input)
    {
        int result = 0;
        string letter = "";
        for (int i = 0; i < input.Length; i++)
        {
            letter = input.Remove(0, i).Remove(1).ToLower();
            if (letter == "a" || letter == "e" || letter == "i" || letter == "o" || letter == "u" || letter == "l" || letter == "n" || letter == "r" || letter == "s" || letter == "t")
            {
                result++;
            }
            if (letter == "d" || letter == "g")
            {
                result += 2;
            }
            if (letter == "b" || letter == "c" || letter == "m" || letter == "p")
            {
                result += 3;
            }
            if (letter == "f" || letter == "h" || letter == "v" || letter == "w" || letter == "y")
            {
                result += 4;
            }
            if (letter == "k")
            {
                result += 5;
            }
            if (letter == "j" || letter == "x")
            {
                result += 8;
            }
            if (letter == "q" || letter == "z")
            {
                result += 10;
            }
        }
        return result;
    }
}