// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    class B0 { public virtual string M() => "b"; }
    class D : B0 { public override string M() => "d"; public string A() { return this.M(); } public string B() { return base.M(); } }
    static void Run(bool c)
    {
        int x = 1;
        /*@a*/if (c)
        {
            x++;
            Console.WriteLine(new D().A());
        }
        else
        {
            x--;
            Console.WriteLine(new D().B());
        }
        Console.WriteLine(x);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
