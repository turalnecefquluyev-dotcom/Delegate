using System;

public class MyClass
{
    private string _storedString;

    public MyClass(string str) => _storedString = str;

    public void Space(string str)
    {
        if (string.IsNullOrEmpty(str)) return;
        Console.WriteLine(string.Join("_", str.ToCharArray()));
    }

    public void Reverse(string str)
    {
        if (string.IsNullOrEmpty(str)) return;
        char[] charArray = str.ToCharArray();
        Array.Reverse(charArray);
        Console.WriteLine(new string(charArray));
    }
}

class Program
{
    static void Main()
    {
        MyClass obj = new MyClass("Hello");

        obj.Space("Hello");
        obj.Reverse("Hello");
    }
}