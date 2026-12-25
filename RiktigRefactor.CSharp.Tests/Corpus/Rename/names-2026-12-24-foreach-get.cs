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
class C { public string S = ""; }
static class X { public static IEnumerator<int> GetEnumerator(this C c, [CallerMemberName] string e = "") { Console.WriteLine(e); yield break; } }
class O { public static void /*@a*/Total() { foreach (var x in new C()) { } } }
static class Program { static void Main() { O.Total(); } }
