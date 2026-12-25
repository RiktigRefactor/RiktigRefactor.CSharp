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
class C { public void Dispose([CallerMemberName] string e = "") => Console.WriteLine(e); }
ref struct R { public void Dispose([CallerMemberName] string e = "") => Console.WriteLine(e); }
class O { public static void /*@a*/Total() { using var r = new R(); } }
static class Program { static void Main() { O.Total(); } }
