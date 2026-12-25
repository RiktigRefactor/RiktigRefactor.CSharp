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
class C { public string this[int i, [CallerMemberName] string e = ""] => e; }
class O { public static string /*@a*/Total() => new C()[1]; }
static class Program { static void Main() { Console.WriteLine(O.Total()); } }
