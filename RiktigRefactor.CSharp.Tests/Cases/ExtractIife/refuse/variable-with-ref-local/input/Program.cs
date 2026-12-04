using System;

class Program
{
    static void Main()
    {
        int level = 1;
        ref int alias = ref level;
        /*[*/level = 2;/*]*/
        Console.WriteLine(alias);
    }
}
