// ATTACK sel Extracted
using System;
using System.Numerics;
class P { static T Sum<T>(T[] xs) where T : INumber<T> { T acc = T.Zero; foreach (var x in xs) { acc = /*[sel*/acc + x * T.CreateChecked(2)/*]sel*/; } return acc; } static void Main() { Console.WriteLine(Sum(new[] { 1, 2, 3 }) + " " + Sum(new[] { 1.5, 2 })); } }
