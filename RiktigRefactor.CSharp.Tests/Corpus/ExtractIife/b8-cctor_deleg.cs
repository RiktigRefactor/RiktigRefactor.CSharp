// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK g -
// ATTACK h -
// ATTACK i -
// ATTACK j -
class G1 { public static List<Func<int>> L = new();
    static G1() { void Add() { /*[a*/L.Add(() => 1);/*]a*/ } Add(); Add(); Console.WriteLine(ReferenceEquals(L[0], L[1])); } }
class G2 { public static List<Func<int>> L = new();
    static readonly Action Twice = () => { /*[b*/L.Add(() => 1);/*]b*/ };
    public static void Run() { Twice(); Twice(); Console.WriteLine(ReferenceEquals(L[0], L[1])); } }
class G3 { public static List<Func<int>> L = new();
    static int Init() { for (int i = 0; i < 2; i++) { /*[c*/L.Add(() => 1);/*]c*/ } return 0; }
    static int dummy = Init();
    public static void Run() { Console.WriteLine(ReferenceEquals(L[0], L[1])); } }
class G4 { public static List<Func<int, int>> L = new(); static int Id(int v) => v;
    static G4() { for (int i = 0; i < 2; i++) { /*[d*/L.Add(Id);/*]d*/ } Console.WriteLine(ReferenceEquals(L[0], L[1])); }
    public static void Run() { for (int i = 0; i < 2; i++) { /*[e*/L.Add(Id);/*]e*/ } Console.WriteLine(ReferenceEquals(L[2], L[3])); } }
class G5<T> { public static List<Func<T, T>> L = new(); static T Id(T v) => v;
    public static void Run<U>() { for (int i = 0; i < 2; i++) { /*[f*/L.Add(Id); L.Add(v => v); L.Add(static v => { _ = typeof(U); return v; });/*]f*/ }
        Console.WriteLine(ReferenceEquals(L[0], L[3]) + " " + ReferenceEquals(L[1], L[4]) + " " + ReferenceEquals(L[2], L[5])); } }
struct St { public static List<Func<int>> L = new(); int f; public St(int z) { f = z; for (int i = 0; i < 2; i++) { /*[g*/L.Add(() => 1);/*]g*/ } Console.WriteLine(ReferenceEquals(L[0], L[1])); } }
class G6 { public static List<Delegate> L = new();
    public static void Run() { for (int i = 0; i < 2; i++) { /*[h*/L.Add((Func<int, int>)Loc); static int Loc(int v) => v;/*]h*/ } Console.WriteLine(ReferenceEquals(L[0], L[1]));
      for (int i = 0; i < 2; i++) { /*[i*/L.Add(new Func<int>(() => 5)); L.Add((Action)delegate { });/*]i*/ } Console.WriteLine(ReferenceEquals(L[2], L[4]) + " " + ReferenceEquals(L[3], L[5]));
      for (int i = 0; i < 2; i++) { /*[j*/L.Add(new Func<int, int>(Loc2)); static int Loc2(int v) => v; L.Add(new Func<string?>(new object().ToString));/*]j*/ } Console.WriteLine(ReferenceEquals(L[6], L[8]) + " " + (L[7] == L[9])); } }
class P { static void Main() { _ = G1.L; G2.Run(); G3.Run(); _ = G4.L.Count; G4.Run(); G5<int>.Run<string>(); new St(1); G6.Run(); } }
//// FILE GlobalUsings.cs
global using System;
global using System.Collections.Generic;
global using System.IO;
global using System.Linq;
global using System.Net.Http;
global using System.Threading;
global using System.Threading.Tasks;
