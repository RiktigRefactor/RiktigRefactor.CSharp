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
class P2 { public static string operator +(P2 a, string b) => "<" + b.Length + b + ">"; }
class O { public int Q = 1; public static string F(int /*@a*/total) { return new Exception(new P2() + nameof(total)).Message; } }
static class Program { static void Main() { Console.WriteLine(O.F(1)); } }
