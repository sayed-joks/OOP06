using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FirstProject
{
    internal class Point3D : ICloneable, IComparable<Point3D>
    {
        public double X, Y, Z;

        public Point3D() : this(0, 0, 0) { }
        public Point3D(double value) : this(value, value, value) { }
        public Point3D(double x, double y, double z)
        {
            X = x; Y = y; Z = z;
        }

        public override string ToString()
        {
            return $"Point Coordinates: ({X}, {Y}, {Z})";
        }

        public override bool Equals(object obj)
        {
            if (obj is Point3D p)
                return X == p.X && Y == p.Y && Z == p.Z;
            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(X, Y, Z);
        }

        public static bool operator ==(Point3D p1, Point3D p2)
        {
            if (ReferenceEquals(p1, p2)) return true;
            if (p1 is null || p2 is null) return false;
            return p1.Equals(p2);
        }

        public static bool operator !=(Point3D p1, Point3D p2)
        {
            return !(p1 == p2);
        }

        public object Clone()
        {
            return new Point3D(X, Y, Z);
        }

        public int CompareTo(Point3D other)
        {
            int c = X.CompareTo(other.X);
            return c != 0 ? c : Y.CompareTo(other.Y);
        }
    }
}
