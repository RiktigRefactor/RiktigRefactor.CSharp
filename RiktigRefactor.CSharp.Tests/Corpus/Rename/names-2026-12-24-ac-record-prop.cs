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
[AttributeUsage(AttributeTargets.All)] class Col([CallerMemberName] string n = "none") : Attribute { public string N => n; }
static class H { public static string G(MemberInfo m) => m.GetCustomAttribute<Col>()!.N; }
record O([property: Col] int /*@a*/Total);
static class Program { static void Main() { Console.WriteLine(H.G(typeof(O).GetProperty("To" + "tal") ?? typeof(O).GetProperties().First(q => q.Name != "EqualityContract"))); } }
