// ATTACK a field
// ATTACK b value
using System;
class P
{
    int Prop
    {
        get
        {
            int x = 1; Console.WriteLine(x);
            /*@a*/x = 2;
            Console.WriteLine(x);
            return field;
        }
        set
        {
            int x = 1; Console.WriteLine(x);
            /*@b*/x = 2;
            Console.WriteLine(x);
            field = value;
        }
    }
    static void Main() { var p = new P(); p.Prop = 42; Console.WriteLine(p.Prop); }
}
