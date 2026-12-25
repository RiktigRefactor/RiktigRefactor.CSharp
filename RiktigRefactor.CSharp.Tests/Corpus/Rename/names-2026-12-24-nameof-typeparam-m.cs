// ATTACK a TX
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Nodes;
class O { public static string N</*@a*/T>() => nameof(T); }
static class Program { static void Main() { Console.WriteLine(O.N<int>()); } }
