namespace ForLoopArray
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Array");
            Console.WriteLine("--------");
            string[] HELLO = { "H", "E", "L", "L", "O" };
          
            for (int i = 0; i < HELLO.Length; i++)
            {
                Console.WriteLine(HELLO[i]);
                //vaja teha string array h, e, l, l,o
                //kasuta for loopi iga tähe välja printimisel
            }
            Console.WriteLine("FOREACH");
            Console.WriteLine("--------");
            foreach ( var item in HELLO)
            {
                Console.WriteLine(item);
            }
            
        }
    }
}