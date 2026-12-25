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
class O { public event Action /*@a*/Total { add => Console.WriteLine(H.N()); remove { } } }
static class Program { static void Main() { new O().Total += () => { }; } }
