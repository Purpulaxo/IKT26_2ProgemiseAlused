namespace IfElseMethodCall
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            Bike();
                        
        }
        static void Bike()
        {
            Console.WriteLine("Kui tahad, siis kirjuta Bike");
            string input = Console.ReadLine();
            if (input == "Bike")

            {
                Console.WriteLine("See on RATTAS");
            }
            else
            {
                Console.WriteLine("See ei ole Rattas");
            }
        }




    }
}
