public static class EliudsEggs
{
    public static int EggCount(int encodedCount)
    {
        int count = 0;
        int j = 0;
        while (encodedCount > (int)Math.Pow((double)2, (double)j))
        {
            j++;
        }
        for (int i = j; i > -1;i--)
        {
            if ((int)Math.Pow((double)2, (double)i) <= encodedCount)
            {
                encodedCount -= (int)Math.Pow((double)2, (double)i);
                count++;
            }
        }
        return count;
    }
}
