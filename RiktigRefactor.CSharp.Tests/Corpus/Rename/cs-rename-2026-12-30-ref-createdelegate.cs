// ATTACK a M1
using System;
class P { static void /*@a*/M() => Console.WriteLine("m"); static void Main() { ((Action)Delegate.CreateDelegate(typeof(Action), typeof(P), "m", true))(); } }
