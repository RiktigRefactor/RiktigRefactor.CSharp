// ATTACK a Q
using System;
using static Sizes;
class Sizes { public const int Size = 4; }
class P { public const int /*@a*/Size = 3; static unsafe void Main() => Console.WriteLine(sizeof(Q.Buffer)); }
class Q { public unsafe struct Buffer { public fixed byte Data[Size]; } }
