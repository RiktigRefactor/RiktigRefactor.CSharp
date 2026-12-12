using System;

class Program
{
    static void Main()
    {
        int level = 1;
        ref int alias = ref level;
        /*[*/level = 2;/*]*/
        Console.WriteLine(alias);
        if (alias != 2) throw new Exception("The ref local must observe the assignment to level.");
    }
}
