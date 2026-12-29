#define SHOP // our shop
using System;

class Program
{
    static void Main()
    {
        var total = 3;
#if SHOP
        total++;
#endif
        if (total != 4) throw new Exception();
    }
}
