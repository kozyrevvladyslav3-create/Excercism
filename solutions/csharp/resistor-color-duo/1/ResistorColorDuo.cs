public static class ResistorColorDuo
{
    public static int Value(string[] colors)
    {
        string result = "";
        string[] colorslist = ["black", "brown", "red", "orange", "yellow", "green", "blue", "violet", "grey", "white"];
        for (int j = 0; j < 2; j++)
        {
            for (int i = 0; i < 10; i++)
            {
                if (colorslist[i] == colors[j])
                {
                    result += i.ToString();
                }
            } 
        }
        return Int32.Parse(result);
    }
}
