public static class SecretHandshake
{
    public static string[] Commands(int commandValue)
    {
        string binary = Convert.ToString(commandValue, 2);
        string[] actions = ["wink", "double blink", "close your eyes", "jump"];
        string[] result;
        int reversed = 1;
        int onecount = 0;
        int h = 0;
        if (binary.Length == 5)
        {
            if (binary.Remove(0, 4) == "1")
            {
                reversed = -1;
            }
            binary = binary.Remove(0, 1);
        }
        for (int i = binary.Length; i > 0; i--)
        {
            if (binary.Remove(i).Remove(0, i - 1) == "1")
            {
                onecount++;
            }
        }
        h = onecount;
        result = new string[onecount];
        Console.Write(binary);
        if (reversed == -1)
        {
            for (int j = binary.Length; j > 0; j--)
            {
                if (binary.Remove(j).Remove(0, j - 1) == "1")
                {
                    result[onecount - 1] = actions[binary.Length - j];
                    onecount--;
                }
            }
        }
        else
        {
            for (int j = 0; j < binary.Length; j++)
            {
                if (binary.Remove(binary.Length - j).Remove(0, binary.Length - j - 1) == "1")
                {
                    result[onecount - h] = actions[j];
                    h--;
                }
            }
        }
        
        return result;
    }
}
