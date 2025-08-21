
// Point p1 = new Point(2, 3);
// Point p2 = p1;

// p2.X = 10;

// Console.WriteLine(p1);
// Console.WriteLine(p2);


struct Point(int X, int Y)
{
    public int X { get; set; } = X;
    public int Y { get; set; } = Y;

    public override string ToString()
    {
        return $"({X}, {Y})";
    }
}