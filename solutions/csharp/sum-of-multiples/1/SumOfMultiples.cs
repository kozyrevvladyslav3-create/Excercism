public static class SumOfMultiples
{
    public static int Sum(IEnumerable<int> multiples, int max)
    {
        int sum = 0;
        var tuple = new List<int>();
        foreach (int number in multiples)
        {
            for (int i = 1; i < max; i++)
            {
                if (number != 0)
                {
                    if (i % number == 0)
                    {
                        tuple.Add(i);
                    }
                }
            }
        }
        tuple = tuple.Distinct().ToList();
        tuple.ForEach(i => Console.Write("{0}\t", i));
        tuple.ForEach(i => sum += i);
        return sum;
    }
}