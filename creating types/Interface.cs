// Circle c = new Circle(5);

// ((IShape)c).Area();

public interface IShape
{
    double Area();
}

public class Circle(double radius) : IShape
{
    private double _radius = radius;
    double IShape.Area()
    {
        return _radius * _radius * Math.PI;
    }
}