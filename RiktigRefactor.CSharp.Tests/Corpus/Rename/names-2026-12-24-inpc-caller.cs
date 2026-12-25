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
class V : INotifyPropertyChanged { public event PropertyChangedEventHandler? PropertyChanged; int t; void On([CallerMemberName] string? n = null) => PropertyChanged?.Invoke(this, new(n)); public int /*@a*/Total { get => t; set { t = value; On(); } } }
static class Program { static void Main() { var v = new V(); v.PropertyChanged += (_, e) => Console.WriteLine(e.PropertyName); v.Total = 2; } }
