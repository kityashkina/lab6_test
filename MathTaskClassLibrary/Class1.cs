using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Text;

namespace MathTaskClassLibrary
{
    public class Geometry
    {
        public int RectangleArea(int a, int b)
        {
            return a * b;
        }
        //для цилиндра (задание2)
        public double VolumeCylinder(double r, double h)
        {
            return Math.PI * r * r * h;
        }
    }
}
  