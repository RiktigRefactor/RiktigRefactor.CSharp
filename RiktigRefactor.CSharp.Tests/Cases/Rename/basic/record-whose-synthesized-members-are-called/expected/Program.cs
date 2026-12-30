using System;

record Shape(string Name);

partial record Parcel<T>(string Name, T Content) : Shape(Name);

partial record Parcel<T>
{
    public bool IsExactly(Type type) => EqualityContract == type;
}

class Program
{
    static void Main()
    {
        var box = new Parcel<int>("crate", 3);
        var same = new Parcel<int>("crate", 3);
        Shape shape = same;
        box.Deconstruct(out var name, out var content);

        Check(box.ToString().EndsWith("{ Name = crate, Content = 3 }"));
        Check(box.Equals(same));
        Check(box.Equals(shape));
        Check(box.Equals((object)same));
        Check(box.GetHashCode() == same.GetHashCode());
        Check((name, content) == ("crate", 3));
        Check(box.IsExactly(typeof(Parcel<int>)));
    }

    static void Check(bool holds)
    {
        if (!holds)
            throw new Exception("The members that the compiler gives the record must do the same.");
    }
}
