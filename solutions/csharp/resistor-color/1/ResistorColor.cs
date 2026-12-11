public static class ResistorColor
{
    public static int ColorCode(string color)
    {
        int result = 0;
        for (int i = 0; i < 10; i++)
        {
            if (Colors()[i] == color)
            {
                result = i;
            }
        }
        return result;
    }

    public static string[] Colors() => ["black", "brown", "red", "orange", "yellow", "green", "blue", "violet", "grey", "white"];
}