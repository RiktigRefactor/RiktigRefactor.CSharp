using System;

class Program
{
    static FormattableString? Text(int number)
    {
        return ((Func<int, FormattableString?>)(static (number) =>
        {
            if (number < 0)
            {
                return default;
            }

            return $"number {number}";
        }))(number);
    }

    static void Main()
    {
        if (Text(-1) is not null || Text(4)?.Format != "number {0}")
        {
            throw new Exception("The string should keep its format.");
        }
    }
}
