using System;

namespace Day1
{
    internal class Program
    {

        static void TestPoint3D()
        {
            Point3D point1;
            Point3D point2;
            Console.WriteLine("Input coordinates for Point 1 (x y z):");
            string[] inputs1 = Console.ReadLine().Split();
            point1 = new Point3D(int.Parse(inputs1[0]), int.Parse(inputs1[1]), int.Parse(inputs1[2]));
            Console.WriteLine("Input coordinates for Point 2 (single value):");
            string input2 = Console.ReadLine();
            point2 = new Point3D(int.TryParse(input2, out int z) ? z : 0);
            Console.WriteLine("Point 1: " + point1.ToString());
            Console.WriteLine("Point 2: " + point2.ToString());
            Console.WriteLine("Are Point 1 and Point 2 equal? " + (point1 == point2));  

        }

        static void TestMath()
        {
            Console.WriteLine("Testing Math operations:");
            double a = 10;
            double b = 5;
            Console.WriteLine($"Add: {Math.Add(a, b)}");
            Console.WriteLine($"Subtract: {Math.Subtract(a, b)}");
            Console.WriteLine($"Multiply: {Math.Multiply(a, b)}");
            try
            {
                double result = Math.Divide(a, b);
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        static void TestDuration()
        {
            Duration duration1 = new Duration(1, 30, 45);
            Duration duration2 = new Duration(5445); 
            Console.WriteLine("Duration 1: " + duration1.ToString());
            Console.WriteLine("Duration 2: " + duration2.ToString());
            Console.WriteLine("Are Duration 1 and Duration 2 equal? " + duration1.Equals(duration2));
            Duration duration3 = duration1 + duration2;
            Console.WriteLine("Duration 3 (Duration 1 + Duration 2): " + duration3.ToString());
            Duration duration4 = duration1 + 500; 
            Console.WriteLine("Duration 4 (Duration 1 + 500 seconds): " + duration4.ToString());
            if(duration1.Equals(duration2))
            {
                Console.WriteLine("Duration 1 and Duration 2 are equal.");
            }
            else
            {
                Console.WriteLine("Duration 1 and Duration 2 are not equal.");
            }
            if(duration1 > duration2)
            {
                Console.WriteLine("Duration 1 is greater than Duration 2.");
            }
            else
            {
                Console.WriteLine("Duration 1 is not greater than Duration 2.");
            }
            duration1--;
            Console.WriteLine("Duration 1: " + duration1.ToString());




        }

        static void Main(string[] args)
        {
            //TestPoint3D();
            //TestMath();
            TestDuration();
        }
    }
}
