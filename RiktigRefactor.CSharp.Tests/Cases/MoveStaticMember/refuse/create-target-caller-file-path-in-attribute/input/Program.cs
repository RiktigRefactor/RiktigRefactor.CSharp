using System.Reflection;

System.Func<int> where = Order.Where;
var path = where.Method.GetCustomAttribute<TagAttribute>()!.Path;
if (path != "Order.cs")
{
    throw new System.Exception($"Got {path}.");
}
