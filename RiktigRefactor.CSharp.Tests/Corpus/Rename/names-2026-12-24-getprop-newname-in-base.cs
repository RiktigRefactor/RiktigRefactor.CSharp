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
class B { public string Sum => "B"; } class O : B { public string /*@a*/Total => "O"; }
static class Program { static void Main() { var q = typeof(O).GetProperty(nameof(O.Total)); Console.WriteLine(q!.GetValue(new O())); } }
