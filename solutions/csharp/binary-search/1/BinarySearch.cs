public static class BinarySearch
{
    public static int Find(int[] input, int value)
    {
        int result = -1;
        for (int i = 0; i < input.Length; i++)
        {
            if (value == input[i])
            {
                result = i;
            }
        }
        return result;
    }
}