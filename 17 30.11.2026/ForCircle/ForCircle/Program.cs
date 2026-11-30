
namespace ForCircle
{ 
    internal class Program 
    { 
        static void Main(string[] args) 
        { 
            Console.WriteLine("Ring");

            double radius;
            double thickness = 0.4;
            string symbol = "*";

            do
            {
                Console.WriteLine("Enter radius: ");
                if (!double.TryParse(Console.ReadLine(), out radius) || radius <= 0)
                {
                    Console.WriteLine("Radius must be a positive number");
                }

            } while (radius <= 0);
            Console.WriteLine();
            double rIn = radius - thickness, rOut = radius + thickness;
            for (double y = radius; y >= -radius; --y)
            {
                for (double x = -radius; x < rOut; x += 0.5)
                {
                    double value = x * x + y * y;
                    if (value >= rIn * rIn && value <= rOut * rOut)
                    {
                        Console.Write(symbol);
                    }
                    else
                    {
                        Console.Write(" ");
                    }
                }
                Console.WriteLine();
            }
            //ringi ümbermõõt ja pindala vaja välja arvutada
            double Radius = radius;
            double Pindala = Math.PI * Radius * Radius;
            double Perimter = 2 * Math.PI * Radius;
            Console.WriteLine("Ümbermõõt on " + Perimter.ToString("0.###") + "m");
            Console.WriteLine("Pindala on " + Pindala.ToString("0.###") + "m");

        }
    }
}
