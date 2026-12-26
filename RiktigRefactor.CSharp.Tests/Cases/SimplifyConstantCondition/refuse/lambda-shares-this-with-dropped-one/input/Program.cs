using System;

class Program
{
    int _total;

    bool IsMethodOfThis()
    {
        var count = 1;
        Action action = () => _total++;
        /*|*/if (false)
        {
            Action never = () => _total += count;
            never();
        }

        return action.Target == this;
    }

    static void Main()
    {
        Check(new Program().IsMethodOfThis(), false);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
