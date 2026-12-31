// ATTACK a Q
using System; using System.ComponentModel.DataAnnotations;
public class Rs { public static string /*@a*/Shrt { get; } = "s"; public static string Nm { get; } = "n"; }
class P { [Display(Name = "Nm", ShortName = "Shrt", ResourceType = typeof(Rs))] public int A { get; set; } static void Main() { try { var d = (DisplayAttribute)typeof(P).GetProperty("A")!.GetCustomAttributes(typeof(DisplayAttribute), false)[0]; Console.WriteLine(d.GetName() + d.GetShortName()); } catch (Exception e) { Console.WriteLine(e.Message); } } }
class Q { }
