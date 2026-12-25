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
class A(params string[] n) : Attribute { public string[] N => n; }
[A("x", nameof(O.Total))] class O { public int /*@a*/Total { get; set; } }
static class Program { static void Main() { Console.WriteLine(string.Join(",", typeof(O).GetCustomAttribute<A>()!.N)); } }
