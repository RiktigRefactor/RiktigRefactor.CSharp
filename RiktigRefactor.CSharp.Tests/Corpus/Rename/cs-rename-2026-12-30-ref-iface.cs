// ATTACK a J1
using System;
using System.Reflection;
interface /*@a*/IFoo { } class P : IFoo { static void Main() { Console.WriteLine(typeof(P).GetInterface("IFoo") != null); } }
