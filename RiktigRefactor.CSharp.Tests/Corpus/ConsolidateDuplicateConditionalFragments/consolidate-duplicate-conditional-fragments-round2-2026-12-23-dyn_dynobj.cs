// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    class DO : System.Dynamic.DynamicObject
    {
        public override bool TryInvokeMember(System.Dynamic.InvokeMemberBinder binder, object?[]? args, out object? result) { Console.WriteLine("invoke " + binder.Name + " " + binder.GetHashCode().Equals(binder.GetHashCode())); result = 1; return true; }
        public static HashSet<object> Binders = new(ReferenceEqualityComparer.Instance);
        public override bool TryGetMember(System.Dynamic.GetMemberBinder binder, out object? result) { Binders.Add(binder); result = Binders.Count; return true; }
    }
    static dynamic d = new DO();
    static void Run(bool c)
    {
        int n = 0;
        /*@a*/if (c)
        {
            n++;
            Console.WriteLine(d.Foo);
        }
        else
        {
            n--;
            Console.WriteLine(d.Foo);
        }
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
