// ATTACK a Chk
using System;
using System.Reflection;
using System.ComponentModel.DataAnnotations;
public class R { public static string /*@a*/Key => "msg"; }
class P { [Required(ErrorMessageResourceType = typeof(R), ErrorMessageResourceName = "Key")] public string? X { get; set; } static void Main() { var p = new P(); try { Validator.ValidateObject(p, new ValidationContext(p)); } catch (Exception e) { Console.WriteLine(e.Message); } } }
