// ATTACK a value
// ATTACK b value
// ATTACK c value
using System;
class P
{
    static int sf = 1;
    static int Bump() => ++sf;
    static int M2(int a, int b) => a * 100 + b;
    static int In(in int p)
    {
        return M2(Bump(), /*[a*/p + 0/*]a*/);
    }
    static int Val(int p)
    {
        return M2(Bump(), /*[b*/p + 0/*]b*/);
    }
    static int In2(in int p)
    {
        return M2(Bump(), /*[c*/-p/*]c*/);
    }
    static void Main()
    {
        Console.WriteLine(In(in sf));
        Console.WriteLine(Val(sf));
        Console.WriteLine(In2(in sf));
    }
}
