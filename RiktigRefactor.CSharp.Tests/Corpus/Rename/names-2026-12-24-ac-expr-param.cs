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
[AttributeUsage(AttributeTargets.All)] class Ce(string v, [CallerArgumentExpression(nameof(v))] string n = "none") : Attribute { public string N => n; }
class O { const string /*@a*/total = "x"; [Ce(total)] public int P => 1; }
static class Program { static void Main() { Console.WriteLine(typeof(O).GetProperties()[0].GetCustomAttribute<Ce>()!.N); } }
