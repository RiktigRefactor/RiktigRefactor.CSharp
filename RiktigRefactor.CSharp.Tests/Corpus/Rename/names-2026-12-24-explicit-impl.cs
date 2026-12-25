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
static class H { public static string N([CallerMemberName] string n = "") => n; }
interface I { string /*@a*/Total { get; } } class O : I { string I.Total => H.N(); }
static class Program { static void Main() { Console.WriteLine(((I)new O()).Total); } }
