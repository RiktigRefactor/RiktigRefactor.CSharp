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
[AttributeUsage(AttributeTargets.All)] class Col([CallerMemberName] string n = "") : Attribute { public string N => n; }
class O { public int /*@a*/Total { [Col] get; set; } }
static class Program { static void Main() { Console.WriteLine(typeof(O).GetProperties()[0].GetMethod!.GetCustomAttribute<Col>()!.N); } }
