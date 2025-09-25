using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week1ObjectOriented.Classes
{
    public class Square:Shape
    {
        private int side;
        //public Square(int s) => side = s;
       public Square(int s)
        {
            if (s > 10)
            {
                throw new Exception("side cannot be greater than 10");
            }
            side = s;
        }
        public Square() { }
        public void setSide(int s)
        {
            side = s;
            
        }
        public override int GetArea()
        {
            return side*side;
        }
        public int Sides { get; set; }
    }
}
