// ATTACK a -
using System;
for (var i = 0; i < 4; i++)
{
    var v = i;
    void Set() { v = 2; }
    /*@a*/if (v == 1) { Console.WriteLine("one"); Set(); }
    if (v == 2) { Console.WriteLine("two"); }
}
