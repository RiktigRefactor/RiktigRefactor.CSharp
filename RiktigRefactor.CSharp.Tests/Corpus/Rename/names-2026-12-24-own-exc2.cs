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
class E : Exception { public string F; public E(string f) { F = f; } }
class O { public static string M(int /*@a*/total) { try { throw new E(nameof(total)); } catch (E e) { return e.F; } } }
static class Program { static void Main() { Console.WriteLine("got " + O.M(1)); } }
