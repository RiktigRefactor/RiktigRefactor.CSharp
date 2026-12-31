// ATTACK a Q
// ATTACK b Q
// ATTACK c Q
using System; using System.IO; using System.Collections.Generic; using System.Runtime.Serialization; using System.ComponentModel.DataAnnotations;
public class P { public static string /*@a*/F => "f"; public static string /*@b*/Msg() => "m"; public static string /*@c*/G { get; } = "g"; }
class X { [Required(ErrorMessageResourceType = typeof(P), ErrorMessageResourceName = "F")] public object? A { get; set; } [Display(ResourceType = typeof(P), Description = "G")] public int B { get; set; } }
class M { static void Main() { var x = new X(); var r = new List<ValidationResult>(); try { Validator.TryValidateObject(x, new ValidationContext(x), r, true); Console.WriteLine(r[0].ErrorMessage); } catch (Exception e) { Console.WriteLine(e.GetType()); } try { Console.WriteLine(((DisplayAttribute)typeof(X).GetProperty("B")!.GetCustomAttributes(typeof(DisplayAttribute), false)[0]).GetDescription()); } catch (Exception e) { Console.WriteLine(e.GetType()); } Console.WriteLine(P.Msg()); } }
class Q { }
