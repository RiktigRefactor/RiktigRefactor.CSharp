// ATTACK a extracted --all
#nullable enable
#pragma warning disable
using System;
class P
{
    static void L(object? o) => Console.WriteLine(o);
class Ar {
 readonly int r;
 public System.Threading.Tasks.Task<string> T;
 public static System.Threading.Tasks.TaskCompletionSource G = new();
 public Ar() {
 T = Run();
 r = 5;
 }
 async System.Threading.Tasks.Task<string> Run() {
 var a = /*[a*/r + 1/*]a*/;
 await G.Task;
 return a + " " + (r + 1);
 }
 }

    static void Main()
    {
        try
        {
            var ar = new Ar(); Ar.G.SetResult(); L(ar.T.Result);
        }
        catch (Exception e) { L(e.GetType().Name); }
    }
}
