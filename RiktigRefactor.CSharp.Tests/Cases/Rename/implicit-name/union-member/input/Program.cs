using System;

record Dog(string Name);

record Cat(string Name);

[System.Runtime.CompilerServices.Union]
struct Pet : System.Runtime.CompilerServices.IUnion
{
    readonly object value;

    public Pet(Dog dog) => value = dog;

    public Pet(Cat cat) => value = cat;

    public object Value => value;

    public bool HasValue => value != null;

    public bool TryGetValue(out Dog dog)
    {
        dog = value as Dog;
        return dog != null;
    }

    public bool /*|*/TryRead(out Cat cat)
    {
        cat = null;
        return false;
    }
}

class Program
{
    static void Main()
    {
        Pet pet = new Cat("Tom");
        string text = pet is Cat cat ? cat.Name : "not a cat";
        Console.WriteLine(text);
        if (text != "Tom")
            throw new Exception("union pattern changed: " + text);
    }
}

namespace System.Runtime.CompilerServices
{
    class UnionAttribute : Attribute
    {
    }

    interface IUnion
    {
        object Value { get; }
    }
}
