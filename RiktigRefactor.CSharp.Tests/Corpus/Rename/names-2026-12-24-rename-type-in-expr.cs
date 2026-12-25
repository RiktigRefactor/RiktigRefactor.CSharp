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
class S { public static string A(object o, [CallerArgumentExpression(nameof(o))] string e = "") => e; }
class /*@a*/T1 { public static int Z = 1; }
static class Program { static void Main() { Console.WriteLine(S.A(T1.Z)); } }
