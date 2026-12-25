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
class O { public string /*@a*/Total => "O"; }
static class Program { static void Main() { Console.WriteLine(typeof(O).GetProperty(name: nameof(O.Total), bindingAttr: BindingFlags.Public | BindingFlags.Instance)!.GetValue(new O())); } }
