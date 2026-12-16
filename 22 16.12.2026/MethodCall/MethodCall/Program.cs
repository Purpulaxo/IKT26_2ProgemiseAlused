using System.Runtime.InteropServices;

namespace MethodCall
    
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Method call");
            Counter counter = new Counter();
            counter.ShowNumber();
        }
    }
    class Counter
    {
        public int Number = 5;
        public void ShowNumber()
        {
            Console.WriteLine(Number);
        }
    }
}
