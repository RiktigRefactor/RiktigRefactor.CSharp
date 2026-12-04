using System;

class Button
{
    event Action Clicked;

    int clicks = 1;

    static Action Same(Action action) => action;

    Action Handler() => /*[*/Same(() => Console.WriteLine(clicks))/*]*/;

    static void Main()
    {
        var button = new Button();
        button.Clicked += button.Handler();
        button.Clicked -= button.Handler();
        Console.WriteLine(button.Clicked == null ? "unsubscribed" : "subscribed");
    }
}
