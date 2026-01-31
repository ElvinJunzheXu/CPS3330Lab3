namespace Lab3;

public class MinLib
{
    public double Min(double a, double b)
    {
        return Math.Min(a,b);
    }
    public double Min(double a,double b, double c)
    {
        return Math.Min(Math.Min(a,b),c);
    }
}

