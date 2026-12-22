// ATTACK a await
// ATTACK b nameof
// ATTACK c await
// ATTACK d nameof
// ATTACK e var
using System;
using System.Threading.Tasks;
class P
{
    static int /*@a*/F(Task<int> t) => -1;
    static string /*@b*/G(object o) => "G called";
    static string /*@d*/G2(string s) => "G2 called";
    static async Task<int> Run()
    {
        var t = Task.FromResult(42);
        await Task.Yield();
        var /*@c*/w = Task.FromResult(1);
        int r = F(t) + (w).Result;
        return r;
    }
    static ref int /*@e*/R(int a, int b) => ref arr[a + b];
    static int[] arr = new int[10];
    static void Main()
    {
        Console.WriteLine(Run().Result);
        int q = 0;
        Console.WriteLine(nameof(q));
        Console.WriteLine(G(q));
        Console.WriteLine(nameof(String.Length));
        R(1, 2) = 5;
        Console.WriteLine(arr[3]);
    }
}
