// ATTACK a -
﻿using System;
class P
{
    static void Main()
    {
        var v = 1;
        /*@a*/if (v == 1) { Console.WriteLine("öne"); }
        if (v == 2) { Console.WriteLine("two"); }
    }
}
