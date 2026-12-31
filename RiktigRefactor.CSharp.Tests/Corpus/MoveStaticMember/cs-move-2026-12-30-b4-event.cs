// ATTACK a Q
// ATTACK b Q
using System;
class P { public static event Action<int>? /*@a*/E { add { Console.WriteLine("add"); h += value; } remove { h -= value; } } internal static Action<int>? h; public static event EventHandler /*@b*/G = null!; static void Main() { E += H; h!(1); E -= H; Console.WriteLine(h == null); P.G += (s, e) => { }; } static void H(int i) => Console.WriteLine(i); }
class Q { }
