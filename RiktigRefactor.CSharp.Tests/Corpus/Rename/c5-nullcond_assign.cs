// ATTACK a Y
// ATTACK b Z
// ATTACK c On
using System;
class C { public int /*@a*/X; public C? /*@b*/Next; public event Action? /*@c*/Ev; public int this[int i] { get => X; set => X = value + i; } public void Fire() => Ev?.Invoke(); }
class P { static int N() { Console.WriteLine("N"); return 1; } static void Main() { C? c = null; c?.X = N(); c?.Next?.X = N(); c = new C(); c?.X = N(); c?.Next?.X = N(); c?.X += 2; c?[1] = 5; c?.Ev += () => Console.WriteLine("ev"); c.Fire(); Console.WriteLine(c.X); } }
