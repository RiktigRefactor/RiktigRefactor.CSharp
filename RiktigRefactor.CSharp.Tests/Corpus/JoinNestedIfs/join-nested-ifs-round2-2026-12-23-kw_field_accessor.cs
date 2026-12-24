// ATTACK a -
// ATTACK b -
using System;
class P
{
    static object o = 3;
    int Prop
    {
        get
        {
            /*@a*/if (o is int)
            {
                if (o is int @field)
                {
                    Console.WriteLine(@field);
                }
            }
            return field;
        }
        set
        {
            /*@b*/if (o is int)
            {
                if (o is int v2 && v2 == value)
                {
                    field = v2;
                }
            }
            field += value;
        }
    }
    static void Main() { var p = new P(); p.Prop = 3; Console.WriteLine(p.Prop); }
}
