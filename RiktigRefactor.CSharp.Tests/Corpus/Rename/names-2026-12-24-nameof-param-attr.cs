// ATTACK a y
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
class O { [A(nameof(x))] public void M(int /*@a*/x) { } }
static class Program { static void Main() { Console.WriteLine(typeof(O).GetMethods()[0].GetCustomAttribute<A>()!.N); } }
