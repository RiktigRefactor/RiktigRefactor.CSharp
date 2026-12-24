// ATTACK a -
using System;
using System.Threading.Tasks;
object o = 3;
/*@a*/if (await Task.FromResult(true))
{
    if (o is int t && await Task.FromResult(t > 1))
    {
        Console.WriteLine(t);
    }
}
return 0;
