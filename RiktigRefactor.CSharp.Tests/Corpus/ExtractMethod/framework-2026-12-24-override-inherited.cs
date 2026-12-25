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
[AttributeUsage(AttributeTargets.Method, Inherited = true)] class Inh : Attribute { } class B { [Inh] public virtual int M(int n) => n; } class C : B { public override int M(int n) { return /*[sel*/n + 1/*]sel*/; } }
static class Program { static void Main() { Console.WriteLine(new C().M(4)); } }
