using System;

class Program
{
    static int Score(string text)
    {
        var total = 0;
        foreach (var letter in text)
        {
            if (letter == ' ')
            {
                continue;
            }

            switch (letter)
            {
                case 'a':
                    total += 5;
                    break;
                default:
                    try
                    {
                        total += int.Parse(letter.ToString());
                    }
                    catch (FormatException)
                    {
                        total--;
                    }

                    break;
            }
        }

        return total;
    }

    static int Twice(string word)
    {
        string text = word.Trim();
        var total = 0;
        foreach (var letter in text)
        {
            if (letter == ' ')
            {
                continue;
            }

            switch (letter)
            {
                case 'a':
                    total += 5;
                    break;
                default:
                    try
                    {
                        total += int.Parse(letter.ToString());
                    }
                    catch (FormatException)
                    {
                        total--;
                    }

                    break;
            }
        }
        var result = total;
        return result * 2;
    }

    static void Main()
    {
        Check(Twice(" a 3b"), 14);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
