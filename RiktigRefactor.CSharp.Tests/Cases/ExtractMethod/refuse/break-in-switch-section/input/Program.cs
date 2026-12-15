using System;

class Program
{
    static void Main()
    {
        var count = 0;
        foreach (var code in new[] { 1, 2, 1 })
        {
            switch (code)
            {
                case 1:
                    /*[*/count++;
                    break;/*]*/
                default:
                    count += 10;
                    break;
            }
        }

        if (count != 12)
        {
            throw new Exception($"Two ones and a two should count 12, but counted {count}.");
        }
    }
}
