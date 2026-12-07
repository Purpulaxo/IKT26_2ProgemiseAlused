namespace DictonaryCountryCode
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("");
            var countries = new Dictionary<string, string>()
            {
                {"fi", "Finland" },
                {"se", "Sweden" },
                {"de", "Germany" },
                {"fr", "France" },
                {"es", "Spain" },
            };

            //Küsi kasutajaly riigikoodi.
            //kui kood on sõnastolis, kuva vastava riigi nimi.
            //kui kood ei leidu, kuva teade: "Sellist riiki ei leitud."
            //Kuva foreach-trükliga kõik riigikoodid ja riikide nimed
            Console.WriteLine("Sisesta riigikood");
            string code = Console.ReadLine();

            if (countries.ContainsKey(code))
            {
                Console.WriteLine("Riik on:" + countries[code]);
            }
            else
            {
                Console.WriteLine("Sellist riiki ei ole");
            }
            Console.WriteLine("---------------------------------------------");
            foreach (var country in countries)
            {
                if (country.Key == code)
                {
                    Console.WriteLine(country.Value);
                }
            }
         }
    }
}
