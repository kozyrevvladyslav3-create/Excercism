public static class SaddlePoints
{
    public static IEnumerable<(int, int)> Calculate(int[,] matrix)
    {
        var result = new List<(int, int)>();
        int lenr = matrix.GetLength(0);
        int lenc = matrix.GetLength(1);
        for (int r = 0; r < lenr; r++)
        {
            int minr = matrix[r, 0];
            for (int scol = 1; scol < lenc; scol++)
            {
                if (matrix[r, scol] > minr)
                {
                    minr = matrix[r, scol];
                }
            }
            for (int c = 0; c < lenc; c++)
            {
                int maxc = matrix[0, c];
                for (int srow = 1; srow < lenr; srow++)
                {
                    if (matrix[srow, c] < maxc)
                    {
                        maxc = matrix[srow, c];
                    }
                }
                if (matrix[r, c] == minr && matrix[r, c] == maxc)
                {
                    result.Add((r + 1, c + 1));
                }
            }
        }
        return result;
    }
}