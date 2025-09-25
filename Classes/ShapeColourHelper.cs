using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week1ObjectOriented.Classes
{
    public static class ShapeColourHelper
    {
        public static Shape AddColour(Shape s)
        {
            s.Colour = "Red";
            return s;
        }
        public static Shape ChangeColour(Shape s)
        {
            s.Colour = "Blue";
            return s;

        }
    }
}
