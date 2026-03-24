using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyTypeVector
{
    public class Vector
    {
        private int x;
        private int y;
        private int z;

        public Vector(int x, int y, int z)
        {
            this.x = x;
            this.y = y;
            this.z = z;
        }

        public override string ToString()
        {
            return $"({x}, {y}, {z})";
        }

        public int getX()
        {
            return x;
        }

        public int getY()
        {
            return y;
        }

        public int getZ()
        {
            return z;
        }

        public static Vector operator +(Vector a, Vector b)
        {
            return new Vector((a.x+b.x), (a.y + b.y), (a.z + b.z));
        }

        public static Vector operator -(Vector a, Vector b)
        {
            return new Vector((a.x - b.x), (a.y - b.y), (a.z - b.z));
        }

        public static Vector vectorProduct(Vector a, Vector b)
        {
            return new Vector((a.y * b.z - a.z * b.y), (a.z * b.x - a.x * b.z), (a.x * b.y - a.y * b.x));
        }

        public static int operator *(Vector a, Vector b)
        {
            return ((a.x * b.x) + (a.y * b.y) + (a.z * b.z));
        }

        public double lengthVector()
        {
            return Math.Round(Math.Sqrt(Math.Pow(this.x, 2) + Math.Pow(this.y, 2) + Math.Pow(this.z, 2)), 2);
        }

        public override bool Equals(object? obj)
        {
            if (!(obj is Vector) || obj == null)
            {
                return false;
            }
            Vector vector = (Vector)obj;
            return this.x == vector.x && this.y == vector.y && this.z == vector.z;
        }

    }
}
