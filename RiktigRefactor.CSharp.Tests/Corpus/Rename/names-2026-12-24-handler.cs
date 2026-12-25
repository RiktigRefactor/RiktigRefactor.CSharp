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
[InterpolatedStringHandler] ref struct Hh { string s; public Hh(int l, int c, [CallerMemberName] string n = "") { s = n; } public void AppendLiteral(string x) { } public void AppendFormatted<T>(T t, [CallerArgumentExpression(nameof(t))] string e = "") { s += "|" + e; } public string S => s; }
class O { static string L(Hh h) => h.S; public static string /*@a*/Total(int total) => L($"a{total}"); }
static class Program { static void Main() { Console.WriteLine(O.Total(1)); } }
