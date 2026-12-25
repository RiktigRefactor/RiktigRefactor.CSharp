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
class O { public static string /*@a*/Total() => "O"; }
static class Program { static void Main() { Console.WriteLine(((Func<string>)Delegate.CreateDelegate(typeof(Func<string>), typeof(O), nameof(O.Total)))()); } }
