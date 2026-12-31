// ATTACK a value
// ATTACK b sender
using System;
delegate int D(int /*@a*/x); class P { static event EventHandler? E; static void Main() { D d = delegate (int /*@b*/y) { return y + 1; }; Console.WriteLine(d(x: 2)); E?.Invoke(null, EventArgs.Empty); } }
