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
class C(int x, [CallerArgumentExpression(nameof(x))] string e = "") { public string S => e; }
class D(int /*@a*/total) : C(total);
static class Program { static void Main() { Console.WriteLine(new D(1).S); } }
