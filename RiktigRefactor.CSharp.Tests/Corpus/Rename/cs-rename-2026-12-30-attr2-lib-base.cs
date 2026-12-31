// ATTACK a AllowMultiple
using System;
using System.Reflection;
[AttributeUsage(AttributeTargets.All)] class B : Attribute { public bool /*@a*/Y { get; set; } }
[B(Y = true)] class P { static void Main() { Console.WriteLine(typeof(P).GetCustomAttribute<B>()!.Y); } }
