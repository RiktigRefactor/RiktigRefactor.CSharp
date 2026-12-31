// ATTACK a Q
using System;
unsafe struct Buffer { public fixed byte Data[P.Size]; }
class Base { public const int Size = 4; }
class P : Base
{
    public new const int /*@a*/Size = 3;
    static unsafe void Main() => Console.WriteLine(sizeof(Buffer));
}
class Q { }
