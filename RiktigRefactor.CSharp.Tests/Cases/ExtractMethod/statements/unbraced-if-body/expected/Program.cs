using System;

class Program
{
    static void Main()
    {
        var total = 0;
        foreach (var value in new[] { 1, 2, 3, 4 })
            if (value % 2 == 0)
                total = Extracted(total, value);
            else
                total += value;

        if (total != 64)
        {
            throw new Exception($"Odd values should be added and even ones added ten times, giving 64, but gave {total}.");
        }
    }

    private static int Extracted(int total, int value)
    {
        total += value * 10;
        return total;
    }
}
