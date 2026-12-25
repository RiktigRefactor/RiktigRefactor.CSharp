// ATTACK a Sum
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Nodes;
static class H { public static string N([CallerMemberName] string n = "") => n; }
class B { public virtual string /*@a*/Total() => "b"; } class C : B { public override string Total() => H.N(); } class D : C { public override string Total() => base.Total() + H.N(); }
static class Program { static void Main() { Console.WriteLine(new D().Total()); } }
