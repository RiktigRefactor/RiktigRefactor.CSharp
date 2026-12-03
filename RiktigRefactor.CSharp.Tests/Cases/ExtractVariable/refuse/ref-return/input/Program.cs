using System;

class Program
{
    static int[] Values = new int[1];

    static ref int First() => ref Values[0];

    static void Main()
    {
        /*[*/First()/*]*/ += 4;
        if (Values[0] != 4)
        {
            throw new Exception("Expected 4.");
        }
    }
}
