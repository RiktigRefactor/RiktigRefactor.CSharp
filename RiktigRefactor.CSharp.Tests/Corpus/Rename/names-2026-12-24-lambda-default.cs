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
class O { public static string /*@a*/Total() { Func<string> f = () => H.N(); string G() => H.N(); return f() + G(); } }
static class Program { static void Main() { Console.WriteLine(O.Total()); } }
