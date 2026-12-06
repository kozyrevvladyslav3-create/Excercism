public static class ReverseString
{
    public static string Reverse(string input)
    {
        string output = "";
        for (int i = input.Length; i > 0; i--)
        {
            output += input.Remove(i).Remove(0, i - 1);
        }
        return output;
    }
}