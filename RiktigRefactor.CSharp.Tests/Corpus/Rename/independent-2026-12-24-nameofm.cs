// ATTACK a nameof
// ATTACK b @nameof
// ATTACK c default
// ATTACK d typeof
// ATTACK e await
// ATTACK f async
using System;
using System.Threading.Tasks;
class P
{
    static string /*@a*//*@b*//*@c*//*@d*//*@e*//*@f*/Label(object o) => "L" + o;
    static int x = 3;
    static async Task<string> A() { await Task.Yield(); return nameof(x) + Label(x); }
    static void Main()
    {
        Console.WriteLine(nameof(x));
        Console.WriteLine(Label(x));
        Console.WriteLine(A().Result);
        Func<int, Task<string>> f = async y => nameof(y);
        Console.WriteLine(f(1).Result);
    }
}
