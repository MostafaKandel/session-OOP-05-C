using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace session_OOP_05_C
{
    internal class Circle: ICircle
    {
        public double Radius { get; set; }
        public double Area
        {
            get { return Math.PI * Radius * Radius; }
        }
        public Circle(double radius)
        {
            Radius = radius;
        }
        public void DisplayShapeInfo()
        {
            Console.WriteLine($"Circle with Radius: {Radius}, Area: {Area}");
        }

    }
}
