// ATTACK a second
// ATTACK b second
// ATTACK c second
// ATTACK d second
// ATTACK e second
using System;
using System.Collections.Generic;
using System.Linq;
class P
{
    static void L(object o) => Console.WriteLine(o);
    static void Main()
    {
        int x = 1;
        {
            /*@a*/x = 2;
            L(x);
        }
        {
            /*@b*/x = 3;
        }
        L(x);
        switch (x)
        {
            case 3:
                /*@c*/x = 4;
                L(x);
                break;
            case 4:
                L(x);
                break;
        }
        if (x > 0) /*@d*/x = 9;
        L(x);
        lab: /*@e*/x = 10; L(x);
        if (x == 0) goto lab;
    }
}
