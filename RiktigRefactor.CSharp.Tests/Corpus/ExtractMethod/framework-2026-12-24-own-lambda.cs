// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
[AttributeUsage(AttributeTargets.All)] class Own : Attribute { public string N = "own"; }
[AttributeUsage(AttributeTargets.All)] class Named([CallerMemberName] string n = "none") : Attribute { public string N => n; }
[AttributeUsage(AttributeTargets.All)] class Gen<T> : Attribute { }
class Val : ValidationAttribute { }
class C { public static Func<int, int> M() => [Own] (int b) => /*[sel*/b * 3/*]sel*/; }
static class Program { static void Main() { Console.WriteLine(C.M()(3) + C.M().Method.GetCustomAttribute<Own>()!.N); } }
