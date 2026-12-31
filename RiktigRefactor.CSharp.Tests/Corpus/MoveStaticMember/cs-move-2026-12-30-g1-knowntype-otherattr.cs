// ATTACK a Q
using System; using System.ComponentModel.DataAnnotations; using System.Collections.Generic;
class P { public static ValidationResult? /*@a*/Chk(object o, ValidationContext c) => ValidationResult.Success; }
class X { [CustomValidation(typeof(P), nameof(P.Chk))] public int A { get; set; } }
class M { static void Main() { try { Console.WriteLine(Validator.TryValidateObject(new X(), new ValidationContext(new X()), new List<ValidationResult>(), true)); } catch (Exception e) { Console.WriteLine(e.GetType()); } } }
class Q { }
