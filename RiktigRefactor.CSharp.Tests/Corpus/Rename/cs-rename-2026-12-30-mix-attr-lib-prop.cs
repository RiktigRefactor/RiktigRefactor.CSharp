// ATTACK a ErrorMessage
using System;
using System.Reflection;
using System.ComponentModel.DataAnnotations;
class B : RequiredAttribute { private string? /*@a*/Y { get; set; } public string? G() => Y; }
class P { [B(ErrorMessage = "s")] public string? S { get; set; } static void Main() { Console.WriteLine(typeof(P).GetProperty("S")!.GetCustomAttribute<B>()!.ErrorMessage); } }
