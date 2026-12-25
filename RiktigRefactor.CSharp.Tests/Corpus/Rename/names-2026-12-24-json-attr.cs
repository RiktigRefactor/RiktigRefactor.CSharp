// ATTACK a Sum
using System.Text.Json.Serialization;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Nodes;
class O { [JsonPropertyName(nameof(Total))] public int /*@a*/Total { get; set; } = 3; }
static class Program { static void Main() { Console.WriteLine(JsonSerializer.Serialize(new O())); } }
