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
class C : System.Collections.IEnumerable { public string S = ""; public void Add(object x, [CallerMemberName] string e = "") => S += e; public System.Collections.IEnumerator GetEnumerator() => throw new Exception(); }
class O { public static string /*@a*/Total() { C c = [1, 2]; return c.S; } }
static class Program { static void Main() { Console.WriteLine(O.Total()); } }
