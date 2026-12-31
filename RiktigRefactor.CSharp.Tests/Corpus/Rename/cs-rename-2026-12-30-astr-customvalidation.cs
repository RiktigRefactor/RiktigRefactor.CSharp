// ATTACK a Chk
using System;
using System.Reflection;
using System.ComponentModel.DataAnnotations;
public class V { public static ValidationResult? /*@a*/Check(object o) => o is 1 ? new ValidationResult("bad") : ValidationResult.Success; }
class P { [CustomValidation(typeof(V), "Check")] public int X { get; set; } = 1; static void Main() { var p = new P(); Console.WriteLine(Validator.TryValidateObject(p, new ValidationContext(p), null, true)); } }
