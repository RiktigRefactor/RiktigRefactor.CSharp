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
class C { public void Deconstruct(out int a, out string b) { a = 1; b = "x"; } }
static class H { public static string N([CallerMemberName] string n = "") => n; }
class O { public static string /*@a*/Total(C c) { var (a, b) = c; return H.N() + b; } }
static class Program { static void Main() { Console.WriteLine(O.Total(new C())); } }
