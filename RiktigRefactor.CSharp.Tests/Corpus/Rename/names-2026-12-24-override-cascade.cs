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
abstract class B { public abstract string /*@a*/Total { get; } } class O : B { public override string Total => H.N(); }
static class Program { static void Main() { Console.WriteLine(new O().Total); } }
