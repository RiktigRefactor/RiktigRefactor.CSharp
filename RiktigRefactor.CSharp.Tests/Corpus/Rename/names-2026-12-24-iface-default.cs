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
interface I { string N([CallerMemberName] string n = "") => n; } class C : I { }
class O { public static string /*@a*/Total(I i) => i.N(); }
static class Program { static void Main() { Console.WriteLine(O.Total(new C())); } }
