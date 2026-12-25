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
class O { [return: Col] public int /*@a*/Total() => 1; }
static class Program { static void Main() { Console.WriteLine(((Col)typeof(O).GetMethods()[0].ReturnParameter.GetCustomAttributes(false)[0]).N); } }
