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
class O</*@a*/T> { public static string N() => nameof(T); }
static class Program { static void Main() { Console.WriteLine(O<int>.N()); } }
