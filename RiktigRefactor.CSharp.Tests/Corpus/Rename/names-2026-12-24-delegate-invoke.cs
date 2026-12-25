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
delegate string D([CallerMemberName] string n = "");
class O { public static string /*@a*/Total() { D d = x => x; return d(); } }
static class Program { static void Main() { Console.WriteLine(O.Total()); } }
