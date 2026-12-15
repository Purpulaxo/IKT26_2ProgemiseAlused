namespace Kujundite_Joonistamine
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Kirjuta mis kujundid sa tahad, kas püramiid, ristkülik, ruut või trapets");
            string input = Console.ReadLine();
            if (input == "püramiid")
            {
                Püramiid();
            }
            else if (input == "ruut")
            {
                Ruut();
            }
            else if (input == "ristkülik")
            {
                Ristkülik();
            }
            else if (input == "trapets")
            {
                Trapets();
            }
            else
            {
                Console.WriteLine("Tuli mingi viga proovi uuesti");
            } 
        }
        static void Püramiid()
        {
                Console.WriteLine("---------------------------------");
                Console.WriteLine("Kirjuta oma püramiidi kõrgus");
                int i, j,n;
                n = Convert.ToInt32(Console.ReadLine());
                for (i = 0; i <= n; i++)
                {
                    for (j = 1; j <= n - i; j++)
                    {
                        Console.Write(" ");
                    }
                    for (j = 1; j <= 2 * i - 1; j++)
                    {
                        Console.Write("*");
                    }
                    Console.WriteLine("\n");
                }
                Console.WriteLine("Kirjuta oma püramiidi andmed");
                Console.WriteLine("Kirjuta A");
                int pyramidA = int.Parse(Console.ReadLine());
                Console.WriteLine("Kirjuta B");
                int pyramidB = int.Parse(Console.ReadLine());
                Console.WriteLine("Kirjuta C");
                int pyramidC = int.Parse(Console.ReadLine());
                double PyramidPerimeter = pyramidA + pyramidB + pyramidC;
                Console.WriteLine("Sinu püramiidi ümbermõõt on: " + PyramidPerimeter);
        }
        static void Ristkülik()
        {
            Console.WriteLine("-------------------------------------");
            Console.WriteLine("Sisesta ristküliku kahe kõlje mõõdud");
            Console.WriteLine("Pikkus");
            double height = double.Parse(Console.ReadLine());
            Console.WriteLine("Laius");
            double width = double.Parse(Console.ReadLine());


            for (int row = 1; row <= width; row++)
            {
                for (int column = 1; column <= height; column++)
                {
                    string mark;
                    if (row == column || row + column <= +1)
                    {
                        mark = "*";
                    }
                    else
                    {
                        mark = "*";
                    }
                    Console.Write(mark);
                }
                Console.WriteLine();
            }
            double RectangleArea = height * width;
            double RectanglePerimeter = 2 * (height * width);
            Console.WriteLine("Sinu ristküliku pindala on: " + RectangleArea);
            Console.WriteLine("Sinu ristküliku ümbermõõt on: " + RectanglePerimeter);
        }
        static void Ruut()
        {
            Console.WriteLine("-------------------------------------");
            Console.WriteLine("Sisesta ruudu külje pikkus");
            int ruutA = int.Parse(Console.ReadLine());
            double ruutArea = ruutA * ruutA;
            double ruutPerimeter = 4 * ruutA;
            Console.WriteLine("Sinu ruut pindala on: " + ruutArea);
            Console.WriteLine("Sinu ruut ümbermõõt on: " + ruutPerimeter);
            Console.WriteLine("-------------------------------------");
            for (int row = 1; row <= ruutA; row++)
            {
                for (int column = 1; column <= ruutA; column++)
                {
                    string mark;
                    if (row == column || row + column <= +1)
                    {
                        mark = "*";
                    }
                    else
                    {
                        mark = "*";
                    }
                    Console.Write(mark);
                }
                Console.WriteLine();
            }
        }
       static void Trapets()
       {
            Console.WriteLine("-------------------------------------");
            Console.WriteLine("Sisesta trapetsi sisendid");
            Console.WriteLine("-------------------------------------");
            Console.WriteLine("alus1");
            int alus1 = int.Parse(Console.ReadLine());
            Console.WriteLine("alus2");
            int alus2= int.Parse(Console.ReadLine());
            Console.WriteLine("Kõrgus");
            int kõrgus = int.Parse(Console.ReadLine());
            Console.WriteLine("sisesta A");
            int A = int.Parse(Console.ReadLine());
            Console.WriteLine("sisesta B");
            int B = int.Parse(Console.ReadLine());
            Console.WriteLine("sisesta C");
            int C = int.Parse(Console.ReadLine());
            Console.WriteLine("sisesta D");
            int D = int.Parse(Console.ReadLine());
            Console.WriteLine("-----------------------------");
            double trapetsArea = ((alus1 + alus2) * kõrgus) / 2;
            Console.WriteLine("Sinu trapetsi pindala on: "+ trapetsArea);
            double trapetsPreimeter = A + B + C + D;
            Console.WriteLine("Sinu trapetsi ümbermõõt on: " + trapetsPreimeter);
        }
    }
}