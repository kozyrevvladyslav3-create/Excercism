public static class ProteinTranslation
{
    public static string[] Proteins(string strand)
    {
        string bite = "";
        string[] answer = ["Methionine", "Phenylalanine", "Leucine", "Serine", "Tyrosine", "Cysteine", "Tryptophan"];
        string[] result = new string[strand.Length / 3];
        int i = 0;
        int j = 0;
        while (strand != "")
        {
            bite = strand.Remove(3);
            if (bite == "AUG")
            {
                result[i] = answer[0];
                j++;
            }
            else if (bite == "UUU" || bite == "UUC")
            {
                result[i] = answer[1];
                j++;
            }
            else if (bite == "UUA" || bite == "UUG")
            {
                result[i] = answer[2];
                j++;
            }
            else if (bite == "UCU" || bite == "UCC" || bite == "UCA" || bite == "UCG")
            {
                result[i] = answer[3];
                j++;
            }
            else if (bite == "UAU" || bite == "UAC")
            {
                result[i] = answer[4];
                j++;
            }
            else if (bite == "UGU" || bite == "UGC")
            {
                result[i] = answer[5];
                j++;
            }
            else if (bite == "UGG")
            {
                result[i] = answer[6];
                j++;
            }
            else if (bite == "UAA" || bite == "UAG" || bite == "UGA")
            {
                strand = strand.Remove(3);
            }
            strand = strand.Remove(0, 3);
            i++;
        }
        string[] fullresult = new string[j];
        for (int h = 0; h < j; h++)
        {
            fullresult[h] = result[h];
        }
        return fullresult;
    }
}