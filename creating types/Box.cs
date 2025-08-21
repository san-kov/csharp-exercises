// Box<int> box = new(42);
// Box<string> boxString = new("hello");

// Console.WriteLine(box.GetValue());
// Console.WriteLine(boxString.GetValue());


public class Box<T>
{
    private T Value;
    public Box(T value)
    {
        Value = value;
    }

    public T GetValue()
    {
        return Value;
    }
}