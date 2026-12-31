// ATTACK a Q
// ATTACK b Q
using System;
struct C { public static C operator +(C a, C b) { Console.WriteLine("unchecked"); return a; } public static C operator checked +(C a, C b) { Console.WriteLine("checked"); return a; } }
class P { public static C /*@a*/F(C a) => checked(a + a); public static int /*@b*/G(int a) { unchecked { a++; } return checked(a + 1) - a; } static void Main() { F(default); Console.WriteLine(G(int.MaxValue)); } }
class Q { }
