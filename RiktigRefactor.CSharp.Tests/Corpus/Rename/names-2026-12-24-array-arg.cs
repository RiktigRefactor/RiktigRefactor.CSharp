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
class O { public int /*@a*/Total; static string J(params string[] a) => string.Join("+", a); public static string F() => J(nameof(Total), "x"); }
static class Program { static void Main() { Console.WriteLine(O.F()); } }
