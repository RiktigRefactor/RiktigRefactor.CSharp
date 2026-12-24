using System;

class Program
{
    static void Main()
    {
        static int Larger(int left, int right)
        {
            return ((Func<int, int, int>)(static (left, right) =>
            {
                if (left > right)
                {
                    return left;
                }

                return right;
            }))(left, right);
        }

        if (Larger(3, 2) != 3 || Larger(3, 4) != 4)
        {
            throw new Exception("The larger number is wrong.");
        }
    }
}
