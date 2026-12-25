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
[AttributeUsage(AttributeTargets.All)] class A : Attribute { public string N { get; set; } = ""; public A(string x = "") { N = x; } }
class O { const string Pre = "col_"; [A(Pre + nameof(Total))] public int /*@a*/Total { get; set; } }
static class Program { static void Main() { Console.WriteLine(typeof(O).GetProperties()[0].GetCustomAttribute<A>()!.N); } }
