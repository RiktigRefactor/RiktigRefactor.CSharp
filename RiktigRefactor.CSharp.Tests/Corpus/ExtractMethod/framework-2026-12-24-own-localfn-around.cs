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
class C { public static string M(int a) { [Own] string L(int b) { return /*[sel*/"l" + b/*]sel*/; } return L(a); } }
static class Program { static void Main() { Console.WriteLine(C.M(1)); } }
