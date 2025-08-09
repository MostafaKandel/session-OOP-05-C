using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace session_OOP_05_C
{
    internal class Rectangle: IRectangle
    {
        public double Length { get; set; }
        public double Width { get; set; }
        public double Area
        {
            get { return Length * Width; }
        }
        public Rectangle(double length, double width)
        {
            Length = length;
            Width = width;
        }
        public void DisplayShapeInfo()
        {
            Console.WriteLine($"Rectangle with Length: {Length}, Width: {Width}, Area: {Area}");
        }
    }
    
    
}
