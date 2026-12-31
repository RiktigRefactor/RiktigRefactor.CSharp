// ATTACK a Q
using System; using System.IO; using System.Collections.Generic; using System.Runtime.Serialization; using System.ComponentModel.DataAnnotations; using System.Xml; using System.Xml.Schema; using System.Xml.Serialization; using System.Reflection;
public class P { public static ValidationResult? /*@a*/Chk(object o, ValidationContext c) => ValidationResult.Success; } class X { [CustomValidation(typeof(P), nameof(P.Chk))] public int A { get; set; } }
class M { static void Main() { try { var x = new X(); var r = new List<ValidationResult>(); Console.WriteLine(Validator.TryValidateObject(x, new ValidationContext(x), r, true) + (r.Count > 0 ? r[0].ErrorMessage : "")); } catch (Exception e) { Console.WriteLine((e.InnerException ?? e).GetType()); } } }
class Q { }
