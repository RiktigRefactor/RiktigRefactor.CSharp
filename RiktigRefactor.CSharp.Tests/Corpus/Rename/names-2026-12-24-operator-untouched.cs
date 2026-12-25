// ATTACK a Ob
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
class /*@a*/O { public string S = H.N(); public O() { S += H.N(); } public static O operator +(O a, O b) { Console.WriteLine(H.N()); return a; } }
static class Program { static void Main() { _ = new O() + new O(); Console.WriteLine(new O().S); } }
