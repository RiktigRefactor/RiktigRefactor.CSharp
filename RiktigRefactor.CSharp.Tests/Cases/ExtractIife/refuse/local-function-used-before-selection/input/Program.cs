using System;

class Program
{
    static int Rate() => 1;

    static void Main()
    {
        var before = Rate();
        /*[*/int Rate() => 2;
        if (Rate() != 2)
        {
            throw new Exception("inside");
        }/*]*/

        if (before != 2)
        {
            throw new Exception("before " + before);
        }
    }
}
