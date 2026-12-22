// ATTACK a Program
// ATTACK b Program
// ATTACK c Program
using System;
Console.WriteLine("main start");
Console.WriteLine(Other.V);
partial class /*@a*/Helper
{
    static Helper() { Console.WriteLine("Helper cctor"); }
}
partial class /*@b*/Helper2
{
    static int x = Other.Init();
}
class Other { public static int V = 1; public static int Init() { Console.WriteLine("init"); return 0; } }
namespace N { partial class /*@c*/Helper3 { static Helper3() { Console.WriteLine("H3"); } } }
