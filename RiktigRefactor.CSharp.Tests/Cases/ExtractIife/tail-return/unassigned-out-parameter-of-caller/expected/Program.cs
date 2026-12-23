using System;

class Program
{
    static bool TryHalve(int number, out int half)
    {
        half = number / 2;
        return ((Func<int, bool>)(static (number) =>
        {
            if (number % 2 != 0)
            {
                return false;
            }

            return true;
        }))(number);
    }

    static void Main()
    {
        if (!TryHalve(8, out var half) || half != 4 || TryHalve(7, out _))
        {
            throw new Exception("Only even numbers can be halved.");
        }
    }
}
