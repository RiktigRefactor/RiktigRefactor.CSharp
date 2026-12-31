// ATTACK a TotalMoved
// ATTACK b TotalChanged
using System;
using System.ComponentModel;
class A { int v; public event EventHandler? /*@a*/TotalChanged; public int Total { get => v; set { v = value; TotalChanged?.Invoke(this, EventArgs.Empty); } } }
class P { static void Main() { var a = new A(); TypeDescriptor.GetProperties(a)[0].AddValueChanged(a, (s, e) => Console.WriteLine("changed")); a.Total = 3; new Z().Total = 3; } }
class Z { int v; public event EventHandler? /*@b*/E; public int Total { get => v; set { v = value; E?.Invoke(this, EventArgs.Empty); } } }
