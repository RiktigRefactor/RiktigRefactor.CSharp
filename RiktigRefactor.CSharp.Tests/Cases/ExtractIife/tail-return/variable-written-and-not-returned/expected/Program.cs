using System;

class Program
{
    static int Price(int total, int count)
    {
        int rate;
        return ((Func<int, int, int>)(static (count, total) =>
        {
            int rate;
            rate = count > 10 ? 2 : 3;
            total += count * rate;
            if (total > 100)
            {
                total = 100;
                return total;
            }

            return total;
        }))(count, total);
    }

    static void Main()
    {
        if (Price(1, 5) != 16 || Price(90, 20) != 100)
        {
            throw new Exception("A price is wrong.");
        }
    }
}
