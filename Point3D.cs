using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Day1
{
    internal class Point3D : Point
    {
        public int Z { get; set; }
        public Point3D(int x, int y, int z) : base(x, y)
        {
            Z = z;
        }
        public Point3D() : this(0, 0, 0)
        {
        }
        public Point3D(int value) : this(value, value, value)
        {
        }
        public override string ToString()
        {
            return $"Point Coordinates: ({X}, {Y}, {Z})";
        }
        static public explicit operator string(Point3D point)
        {
            return point.ToString();
        }
        static public bool operator ==(Point3D p1, Point3D p2)
        {
            return p1.X == p2.X && p1.Y == p2.Y && p1.Z == p2.Z;
        }
        static public bool operator !=(Point3D p1, Point3D p2)
        {
            return !(p1 == p2);
        }
        public override bool Equals(object? obj)
        {
            if (obj is Point3D other)
            {
                return this == other;
            }
            return false;
        }
    }
}
