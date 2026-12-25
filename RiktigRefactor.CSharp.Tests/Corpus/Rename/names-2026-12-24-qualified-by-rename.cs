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
class B { public static int Sum = 9; }
class O : B { public static string A(object o, [CallerArgumentExpression(nameof(o))] string e = "") => e; public static string F(int /*@a*/total) => A(Sum) + total; }
static class Program { static void Main() { Console.WriteLine(O.F(1)); } }
