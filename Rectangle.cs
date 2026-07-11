using System;

namespace MyProgram
{
    public class Rectangle
    {
        public double Length;
        public double Width;
        public Rectangle(double l, double w)
        {
            Length = l;
            Width = w;
        }
        public double Area => Length * Width;
        public double Perimeter => (Length + Width) * 2;
    }
}