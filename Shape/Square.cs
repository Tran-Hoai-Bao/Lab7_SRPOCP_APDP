using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRPOCP.Shape
{
    internal class Square : IShape
    {
        private double side;
        public Square(double side)
        {
            this.side = side;
        }
        public double Area()
        {
            return side * side;
        }
    }
}
