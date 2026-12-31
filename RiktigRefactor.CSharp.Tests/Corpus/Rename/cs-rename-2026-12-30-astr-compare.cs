// ATTACK a Chk
using System;
using System.Reflection;
using System.ComponentModel.DataAnnotations;
class P { public int /*@a*/Y { get; set; } = 1; [Compare("Y")] public int X { get; set; } = 1; static void Main() { var p = new P(); Console.WriteLine(Validator.TryValidateObject(p, new ValidationContext(p), null, true)); } }
