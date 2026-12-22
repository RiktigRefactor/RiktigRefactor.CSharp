// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK g -
// ATTACK h -
// ATTACK i -
class P {
    void Handle() { }
    Action Make() { Action a; /*[a*/a = () => Handle();/*]a*/ return a; }
    Action Make2() { Action a; /*[b*/a = Handle;/*]b*/ return a; }
    static Action Make3() { Action a; /*[c*/a = () => Console.Write("");/*]c*/ return a; }
    static Action Make4() { Action a; /*[d*/a = static () => Console.Write("");/*]d*/ return a; }
    static void H2() { }
    static Action Make5() { Action a; /*[e*/a = H2;/*]e*/ return a; }
    static void Main() {
        var p = new P();
        Console.WriteLine(p.Make() == p.Make()); Console.WriteLine(p.Make2() == p.Make2()); Console.WriteLine(Make3() == Make3());
        Console.WriteLine(ReferenceEquals(Make3(), Make3())); Console.WriteLine(ReferenceEquals(Make4(), Make4())); Console.WriteLine(ReferenceEquals(Make5(), Make5()));
        int k = 1; var arr = new Action[2];
        for (int i = 0; i < 2; i++) { /*[f*/arr[i] = () => Console.Write(k);/*]f*/ }
        Console.WriteLine(arr[0] == arr[1]);
        for (int i = 0; i < 2; i++) { /*[g*/var z = new[] { 1 }.Select(v => v + 1).Sum(); Console.WriteLine(z);/*]g*/ }
        var r = /*[h*/new[] { 1 }.Select(v => v + k).Sum()/*]h*/;
    }
}
class G<T> { static G() { for (int i = 0; i < 2; i++) { /*[i*/L.Add(() => 1);/*]i*/ } Console.WriteLine(ReferenceEquals(L[0], L[1])); } public static List<Func<int>> L = new(); }
class Q { static void Run() { _ = G<int>.L; } }
//// FILE GlobalUsings.cs
global using System;
global using System.Collections.Generic;
global using System.IO;
global using System.Linq;
global using System.Net.Http;
global using System.Threading;
global using System.Threading.Tasks;
