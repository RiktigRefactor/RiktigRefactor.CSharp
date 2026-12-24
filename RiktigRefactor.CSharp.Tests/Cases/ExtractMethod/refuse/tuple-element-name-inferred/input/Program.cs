using System;

class Program
{
    static void Main()
    {
        var word = "abc";
        var pair = (/*[*/word.Length/*]*/, 1);
        if (pair.Length != 3)
        {
            throw new Exception("length " + pair.Length);
        }
    }
}
