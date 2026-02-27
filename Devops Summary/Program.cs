class Program
{
    static void Main()
    {
        Console.WriteLine(AverageWordLength("A B C."));

        Console.WriteLine(AlphabetIndex("Wow, does that work?"));



    }

    static double AverageWordLength(string text)
    {
        text = text.Replace(".", ""); 

        string[] words = text.Split(' ');
        int totalLength = 0;

        foreach (string word in words)
        {
            totalLength += word.Length;
        }

        double average = (double)totalLength / words.Length;

        return Math.Round(average, 2);
    }


    static string AlphabetIndex(string text)
    {
        string result = "";

        foreach (char c in text.ToLower())
        {
            if (c >= 'a' && c <= 'z')
            {
                result += (c - 'a' + 1) + " ";
            }
        }

        return result.Trim();
    }


}
