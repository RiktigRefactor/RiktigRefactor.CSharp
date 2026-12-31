// ATTACK a Chk
using System;
using System.Reflection;
using System.ComponentModel.DataAnnotations;
public class R { public static string /*@a*/Key => "msg"; }
class P { [Display(ResourceType = typeof(R), Name = "Key")] public string? X { get; set; } static void Main() { Console.WriteLine(typeof(P).GetProperty("X")!.GetCustomAttribute<DisplayAttribute>()!.GetName()); } }
