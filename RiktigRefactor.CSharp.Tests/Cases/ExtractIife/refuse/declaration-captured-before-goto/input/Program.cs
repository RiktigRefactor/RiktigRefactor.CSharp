using System;

class Program
{
    static void Main()
    {
        Func<int> earlier = () => -1;
        var runs = 0;
        var seen = 0;
        again:
        ;
        /*[*/var value = runs + 5;
        seen = earlier();/*]*/
        if (runs == 0)
        {
            earlier = () => value;
            runs++;
            goto again;
        }

        if (seen != 6)
        {
            throw new Exception("Expected the earlier lambda to see the new value, but it saw " + seen + ".");
        }
    }
}
