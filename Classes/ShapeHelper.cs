using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week1ObjectOriented.Classes
{
    public static class ShapeHelper
    {
        public static Shape AddColour(Shape s)
        {
            s.Colour = "Red";
            return s;
        }
    }
}
