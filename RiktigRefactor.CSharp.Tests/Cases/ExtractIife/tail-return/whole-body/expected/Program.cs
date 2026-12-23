using System;

class Program
{
    static int Sign(int value)
    {
        return ((Func<int, int>)(static (value) =>
        {
            if (value < 0)
            {
                return -1;
            }

            return value == 0 ? 0 : 1;
        }))(value);
    }

    static void Main()
    {
        if (Sign(-5) != -1 || Sign(0) != 0 || Sign(5) != 1)
        {
            throw new Exception("A sign is wrong.");
        }
    }
}
