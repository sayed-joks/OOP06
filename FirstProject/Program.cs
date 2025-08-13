namespace FirstProject
{
    internal class Program
    {
        static Point3D ReadPoint(string name)
        {
            Console.WriteLine($"Enter {name} coordinates:");
            double x, y, z;

            Console.Write("X: ");
            while (!double.TryParse(Console.ReadLine(), out x))
                Console.Write("Invalid, enter again: ");

            Console.Write("Y: ");
            try { y = double.Parse(Console.ReadLine()); }
            catch { y = 0; }

            Console.Write("Z: ");
            try { z = Convert.ToDouble(Console.ReadLine()); }
            catch { z = 0; }

            return new Point3D(x, y, z);
        }
        static void Main(string[] args)
        {
            Point3D P = new Point3D(10, 10, 10);
            Console.WriteLine(P);

            Point3D P1 = ReadPoint("P1");
            Point3D P2 = ReadPoint("P2");

            if (P1 == P2)
                Console.WriteLine("P1 and P2 are equal.");
            else
                Console.WriteLine("P1 and P2 are not equal.");

            Point3D[] arr = { new Point3D(3, 2, 5), new Point3D(1, 7, 9), new Point3D(1, 3, 4), new Point3D(2, 2, 2) };
            Array.Sort(arr);
            foreach (var item in arr) Console.WriteLine(item);

            Point3D arrClone = (Point3D)P1.Clone();
            Console.WriteLine( arrClone);
        }

    }
}
