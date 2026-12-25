// ATTACK a get_Sum
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Nodes;
class B { public string get_Sum() => "b"; } class O : B { public string /*@a*/get_Total() => "o"; }
static class Program { static void Main() { Console.WriteLine(typeof(O).GetMethod(nameof(O.get_Total))!.Invoke(new O(), null)); } }
