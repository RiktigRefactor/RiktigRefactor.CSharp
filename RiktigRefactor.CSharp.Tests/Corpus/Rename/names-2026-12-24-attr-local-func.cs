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
[AttributeUsage(AttributeTargets.All)] class A(string n) : Attribute { public string N => n; }
static class Program { static void Main() { int /*@a*/total = 1; [A(nameof(total))] void F() { } Action f = F; Console.WriteLine(f.Method.GetCustomAttribute<A>()!.N + total); } }
