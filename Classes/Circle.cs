using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week1ObjectOriented.Classes
{
    public class Circle: Shape
    {
        private int radius;
        public Circle( int r)
        {
            radius = r;
        }
        public override int GetArea()
        {
            return (int)(22/7) * radius * radius;
           // throw new NotImplementedException();
        }
    }
}
