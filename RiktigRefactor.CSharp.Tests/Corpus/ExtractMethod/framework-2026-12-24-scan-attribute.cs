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
class C { [Own] public static int M(int a) => /*[sel*/a * 2/*]sel*/; public static string All() => string.Join(",", typeof(C).GetMethods((BindingFlags)62).Where(m => m.GetCustomAttribute<Own>() != null).Select(m => m.Name)); }
static class Program { static void Main() { Console.WriteLine(C.All() + C.M(2)); } }
