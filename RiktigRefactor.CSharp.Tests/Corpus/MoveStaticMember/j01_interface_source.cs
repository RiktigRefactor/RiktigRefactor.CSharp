// ATTACK 1 T
// ATTACK 2 T
// ATTACK 3 T
// ATTACK 4 T
// ATTACK 5 T
using System;
static class L { public static int Log(string s) { Console.WriteLine(s); return 1; } }
interface I {
    static int X = L.Log("I initialized");
    static int /*@1*/Mm() { Console.WriteLine("Mm"); return 5; }
    static int /*@2*/Pp => 6;
    const int /*@3*/Kk = 7;
    static event Action /*@4*/Ev { add { Console.WriteLine("add"); } remove { } }
    public static int /*@5*/ReadX() => X;
}
class T { }
static class Program { static void Main() {
    Console.WriteLine("start"); Console.WriteLine(I.Mm()); Console.WriteLine("mid"); Console.WriteLine(I.Pp); Console.WriteLine(I.Kk); I.Ev += () => { }; Console.WriteLine("mid2"); Console.WriteLine(I.ReadX()); Console.WriteLine(I.X); Console.WriteLine("end"); } }
