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
class B { public static string /*@a*/Total() => "B"; } class O : B { }
static class Program { static void Main() { Console.WriteLine(typeof(O).GetMethod(nameof(O.Total)) is null); } }
