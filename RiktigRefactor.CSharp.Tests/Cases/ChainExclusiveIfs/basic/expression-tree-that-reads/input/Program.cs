using System;
using System.Linq;

record User(int Id, string Name);

class Program
{
    static string Greet(IQueryable<User> users, int id)
    {
        var greeting = "";
        var matching = users.Where(u => u.Id == id);
        /*|*/if (id == 1)
        {
            greeting += "Welcome back, " + matching.Single().Name;
        }
        if (id == 2)
        {
            greeting += "Hello, " + matching.Single().Name;
        }

        return greeting;
    }

    static void Main()
    {
        var users = new[] { new User(1, "Ada"), new User(2, "Grace") }.AsQueryable();
        if (Greet(users, 1) != "Welcome back, Ada" || Greet(users, 2) != "Hello, Grace")
        {
            throw new Exception(Greet(users, 1));
        }
    }
}
