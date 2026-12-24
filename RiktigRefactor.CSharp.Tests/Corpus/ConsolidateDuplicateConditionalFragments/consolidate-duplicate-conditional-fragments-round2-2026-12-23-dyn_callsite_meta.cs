// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    class Meta : System.Dynamic.IDynamicMetaObjectProvider
    {
        public static int Count;
        public int Go(int a) => a * 2;
        public System.Dynamic.DynamicMetaObject GetMetaObject(System.Linq.Expressions.Expression p)
        {
            Count++;
            return new Inner(p, this);
        }
        class Inner : System.Dynamic.DynamicMetaObject
        {
            public Inner(System.Linq.Expressions.Expression e, object v) : base(e, System.Dynamic.BindingRestrictions.GetTypeRestriction(e, typeof(Meta)), v) { }
            public override System.Dynamic.DynamicMetaObject BindInvokeMember(System.Dynamic.InvokeMemberBinder binder, System.Dynamic.DynamicMetaObject[] args)
            {
                Console.WriteLine("bind " + binder.Name);
                var call = System.Linq.Expressions.Expression.Call(System.Linq.Expressions.Expression.Convert(Expression, typeof(Meta)), typeof(Meta).GetMethod("Go")!, System.Linq.Expressions.Expression.Convert(args[0].Expression, typeof(int)));
                return new System.Dynamic.DynamicMetaObject(System.Linq.Expressions.Expression.Convert(call, typeof(object)), System.Dynamic.BindingRestrictions.GetTypeRestriction(Expression, typeof(Meta)).Merge(System.Dynamic.BindingRestrictions.GetTypeRestriction(args[0].Expression, typeof(int))));
            }
        }
    }
    static dynamic d = new Meta();
    static void Run(bool c)
    {
        int n = 0;
        /*@a*/if (c)
        {
            n++;
            Console.WriteLine(d.Go(n));
        }
        else
        {
            n--;
            Console.WriteLine(d.Go(n));
        }
        Console.WriteLine("count " + Meta.Count);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
