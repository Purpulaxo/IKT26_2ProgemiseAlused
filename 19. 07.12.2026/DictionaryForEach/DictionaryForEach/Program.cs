using System.ComponentModel;

namespace DictionaryForEach
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Dictionary ja foreach");


            
            //var on muutuja    
            var domains = new Dictionary<string, string>()
            {
                {"fi", "Findland" }, 
                {"se", "Sweden" },
                {"de", "Germany" },
                {"fr", "France" },
                {"es", "Spain" },
            };
            //kasutame foreachi

            int i = 0;

            foreach (var domain in domains)
            {
            i++;
            Console.WriteLine($"{domain.Key} - {domain.Value}- {i}");
            }
            int j = 0;
            foreach (var domain in domains)
            {
                j--;
                Console.WriteLine($"{domain.Key} - {domain.Value}- {j}");
            }
        }
    }
}