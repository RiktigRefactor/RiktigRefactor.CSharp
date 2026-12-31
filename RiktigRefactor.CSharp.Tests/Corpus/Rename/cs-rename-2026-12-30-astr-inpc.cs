// ATTACK a Chk
using System;
using System.ComponentModel;
class A : INotifyPropertyChanged { int v; public event PropertyChangedEventHandler? PropertyChanged; public int /*@a*/Total { get => v; set { v = value; PropertyChanged?.Invoke(this, new("Total")); } } }
class P { static void Main() { var a = new A(); TypeDescriptor.GetProperties(a)[0].AddValueChanged(a, (s, e) => Console.WriteLine("changed")); a.Total = 3; } }
