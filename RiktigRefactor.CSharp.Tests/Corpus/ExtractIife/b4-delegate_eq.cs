// ATTACK a - --allow-delegate-identity-changes
// ATTACK b - --allow-delegate-identity-changes
// ATTACK c - --allow-delegate-identity-changes
// ATTACK g - --allow-delegate-identity-changes
// ATTACK h - --allow-delegate-identity-changes
// ATTACK i - --allow-delegate-identity-changes
// ATTACK d - --allow-delegate-identity-changes
// ATTACK e - --allow-delegate-identity-changes
// ATTACK f - --allow-delegate-identity-changes
// ATTACK j - --allow-delegate-identity-changes
// ATTACK l - --allow-delegate-identity-changes
// ATTACK m - --allow-delegate-identity-changes
class P {
    void Handle() { }
    Action Make() { Action a; /*[a*/a = () => Handle();/*]a*/ return a; }
    Action Make2() { Action a; /*[b*/a = Handle;/*]b*/ return a; }
    static Action Make3() { Action a; /*[c*/a = () => Console.Write("");/*]c*/ return a; }
    Action Make4() { Action a; /*[g*/a = () => this.Handle();/*]g*/ return a; }
    Action Make5() { return /*[h*/new Action(() => Handle())/*]h*/; }
    Action Make6() { return /*[i*/new Action(Handle)/*]i*/; }
    static void Main() {
        var p = new P();
        Console.WriteLine(p.Make() == p.Make()); Console.WriteLine(p.Make2() == p.Make2()); Console.WriteLine(Make3() == Make3());
        Console.WriteLine(p.Make4() == p.Make4()); Console.WriteLine(p.Make5() == p.Make5()); Console.WriteLine(p.Make6() == p.Make6());
        int k = 1; var arr = new Action[2];
        for (int i = 0; i < 2; i++) { /*[d*/arr[i] = () => Console.Write(k);/*]d*/ }
        Console.WriteLine(arr[0] == arr[1]);
        string s = "x"; var arr2 = new Func<string>[2];
        for (int i = 0; i < 2; i++) { /*[e*/arr2[i] = s.ToString;/*]e*/ }
        Console.WriteLine(arr2[0] == arr2[1]);
        var arr3 = new Func<int, int>[2];
        for (int i = 0; i < 2; i++) { /*[f*/int L(int v) => v + k; arr3[i] = L;/*]f*/ }
        Console.WriteLine(arr3[0] == arr3[1]);
        var arr4 = new Func<string>[2];
        for (int i = 0; i < 2; i++) { arr4[i] = /*[j*/new Func<string>(s.ToString)/*]j*/; }
        Console.WriteLine(arr4[0] == arr4[1]);
        var arr5 = new Func<int>[2]; int kk = 3;
        for (int i = 0; i < 2; i++) { arr5[i] = /*[l*/new Func<int>(() => kk)/*]l*/; }
        Console.WriteLine(arr5[0] == arr5[1]);
        var arr6 = new Lazy<Func<int>>[2];
        for (int i = 0; i < 2; i++) { arr6[i] = /*[m*/new Lazy<Func<int>>(() => () => kk)/*]m*/; }
        Console.WriteLine(arr6[0].Value == arr6[1].Value);
    }
}
//// FILE GlobalUsings.cs
global using System;
global using System.Collections.Generic;
global using System.IO;
global using System.Linq;
global using System.Net.Http;
global using System.Threading;
global using System.Threading.Tasks;
