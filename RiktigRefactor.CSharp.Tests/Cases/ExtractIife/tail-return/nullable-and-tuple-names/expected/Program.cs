using System;

class Program
{
    static (string? First, int Count) Split(string text)
    {
        return ((Func<string, (string? First, int Count)>)(static (text) =>
        {
            if (text.Length == 0)
            {
                return (null, 0);
            }

            return (text[..1], text.Length);
        }))(text);
    }

    static void Main()
    {
        if (Split("").First is not null || Split("abc").Count != 3 || Split("abc").First != "a")
        {
            throw new Exception("The parts are wrong.");
        }
    }
}
