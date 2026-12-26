using System;

class Program
{
    static int Price(int kind, int count)
    {
        switch (kind)
        {
            case 1:
                /*[*/if (count > 10)
                {
                    return 9 * count;
                }

                return 10 * count;/*]*/
            default:
                count++;
                break;
        }

        return count;
    }

    static void Main()
    {
        Check(Price(1, 20), 180);
        Check(Price(1, 2), 20);
        Check(Price(2, 2), 3);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
