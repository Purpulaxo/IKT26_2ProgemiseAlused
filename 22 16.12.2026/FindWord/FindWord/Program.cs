using System.Text.RegularExpressions;
using System.Text;
using System.Runtime.CompilerServices;

namespace FindWord
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Sisesta otsita sõna");
            Console.WriteLine("Kasuta formaati: s--a, "+
                "Kus - tähisdab tundmatut tähte");
            string choice = Console.ReadLine();
            WordFinder(choice );
            

            
        }
        private static void WordFinder(string choice)
        {
            Regex regularExp = new Regex(@"\b" + choice.Replace("-", "\\"),
                RegexOptions.Compiled | RegexOptions.IgnoreCase);
            try
            {
                using (StreamReader sr = new StreamReader("C:/Users/opilane/Desktop/lemmad.txt", Encoding.Default))
                {
                    int lineNumer = 0;

                    while (sr.EndOfStream == false)
                    {
                        string line = sr.ReadLine();

                        if (line.Length == choice.Length)
                        {
                            MatchCollection matchCollection = regularExp.Matches(line);

                            if (matchCollection.Count > 0)
                            {
                                lineNumer++;

                                Console.WriteLine(lineNumer+ " "+ line);
                            }
                        }
                    }
                    sr.Close();
                }          
            }
            catch (Exception e)
            {
                Console.WriteLine("Ei ole olemas sellise pikkusega sõna");
                Console.WriteLine(e.Message);
                throw;
            }
        }
    }
}
