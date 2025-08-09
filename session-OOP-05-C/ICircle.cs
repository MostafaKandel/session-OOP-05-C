using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace session_OOP_05_C
{
    internal interface ICircle : IShape
    {
        public double Radius { get; set; }
    }
}
