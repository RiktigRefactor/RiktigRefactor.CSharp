using System;

class Button
{
    int _subscribers;

    public event Action Clicked
    {
        add
        {
            Extracted();
        }
        remove
        {
            this._subscribers--;
        }
    }

    private void Extracted()
    {
        this._subscribers++;
    }

    public int Subscribers => this._subscribers;
}

class Program
{
    static void Main()
    {
        var button = new Button();
        button.Clicked += () => { };
        if (button.Subscribers != 1)
        {
            throw new Exception("There should be one subscriber.");
        }
    }
}
