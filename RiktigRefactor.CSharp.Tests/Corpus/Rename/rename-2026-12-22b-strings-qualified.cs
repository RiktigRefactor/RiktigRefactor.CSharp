// ATTACK a MS2
// ATTACK b Ns2
// ATTACK e Check2
// ATTACK f Msg2
using System;
using System.ComponentModel.DataAnnotations;
using System.Runtime.InteropServices;
namespace /*@b*/Ns
{
    class /*@a*/MS : ICustomMarshaler
    {
        public static ICustomMarshaler GetInstance(string cookie) => new MS();
        public void CleanUpManagedData(object o) { }
        public void CleanUpNativeData(IntPtr p) { }
        public int GetNativeDataSize() => -1;
        public IntPtr MarshalManagedToNative(object o) => new IntPtr(-6);
        public object MarshalNativeToManaged(IntPtr p) => "x";
    }
    class Outer { public class /*@c*/Inner { } }
    class /*@d*/G<T> { }
    public class V
    {
        public static ValidationResult? /*@e*/Check(object o, ValidationContext c) => new ValidationResult("custom failed");
        public static string /*@f*/Msg => "resource message";
    }
    public class Model
    {
        [CustomValidation(typeof(V), "Check")] public int A { get; set; }
        [Required(ErrorMessageResourceType = typeof(V), ErrorMessageResourceName = "Msg")] public string? B { get; set; }
    }
}
class P
{
    [DllImport("libc", EntryPoint = "labs")] static extern nint A2([MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Ns.MS")] object o);
    static void Main()
    {
        try { Console.WriteLine(A2("a")); } catch (Exception e) { Console.WriteLine(e.GetType().Name); }
        Console.WriteLine(Type.GetType("Ns.Outer+Inner") != null);
        Console.WriteLine(Type.GetType("Ns.G`1") != null);
        var results = new System.Collections.Generic.List<ValidationResult>();
        try
        {
            Validator.TryValidateObject(new Ns.Model(), new ValidationContext(new Ns.Model()), results, true);
            foreach (var r in results) Console.WriteLine(r.ErrorMessage);
        }
        catch (Exception e) { Console.WriteLine(e.GetType().Name); }
    }
}
