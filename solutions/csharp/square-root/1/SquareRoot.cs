public static class SquareRoot
{
    public static int Root(int number)
    {
        int result = 0;
        int i = 0;
        while (i*i < number)
        {
            i++;
        }
        while (i*i > number)
        {
            i--;
        }
        if (i*i == number)
        {
            return i;
        }
        else
        {
            return 0;
        }
    }
}
