using System;

class Program
{
    static void Main()
    {
        static int Larger(int left, int right)
        {
            return Extracted(left, right);
        }

        if (Larger(3, 2) != 3 || Larger(3, 4) != 4)
        {
            throw new Exception("The larger number is wrong.");
        }
    }

    private static int Extracted(int left, int right)
    {
        if (left > right)
        {
            return left;
        }

        return right;
    }
}
