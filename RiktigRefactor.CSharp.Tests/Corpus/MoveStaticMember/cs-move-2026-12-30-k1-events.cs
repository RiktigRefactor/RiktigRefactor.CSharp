// ATTACK a Q
// ATTACK b Q
using System;
class P { public static event Action /*@a*/E { add { Console.WriteLine("a" + value.Method.Name); } remove { Console.WriteLine("r"); } } static event Action? F0; public static event Action? /*@b*/F { add => F1 += value; remove => F1 -= value; } internal static Action? F1; static void H() => Console.WriteLine("H"); static void Main() { E += H; E -= H; F += H; F += H; F -= H; F1!(); F0?.Invoke(); } }
class Q { }
