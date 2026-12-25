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
class Col([CallerMemberName] string n = "") : Attribute { public string N => n; }
class O { public void /*@a*/Total([Col] int x) { } }
static class Program { static void Main() { Console.WriteLine(typeof(O).GetMethods()[0].GetParameters()[0].GetCustomAttribute<Col>()!.N); } }
