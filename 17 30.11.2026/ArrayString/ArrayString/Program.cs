namespace ArrayString 
{ 
    internal class Program  
    { 
        static void Main(string[] args) 
        { 
            Console.WriteLine("Tuple");


            //näide 1
            var cities = Tuple.Create("Tallinn", "Pariis", "Rooma", "London","Helsingi");
            // tuple all on viis erinevat väärtust ja sellepörast saab
            // juhul 5 item-t sisestada
            Console.WriteLine("Euroopa linnad: "+ cities.Item5);
            Console.WriteLine("------------------------------");
            //näide 2
            string[] city = { "Tallinn", "Pariis", "Rooma", "London", "Helsingi" };
            for (int i = 0; i < city.Length; i++)
            {
                Console.WriteLine("Euroopa linnad:"+ city[i]);
            }
            //for loopi abil kuvatakse kõik city muutuja all olevad
            //väärtused konsoolis. Kui lisan [], siis see tähendab, et 
            //muutuja on massiiv e array
            Console.WriteLine("------------------------------");

            //näide 3
            Console.WriteLine("Euroopa linn: " + city[4]);
            Console.WriteLine("------------------------------");

            //näide 4
            Random Number = new Random();
            int randomNumber = Number.Next(0, 4);
            Console.WriteLine("Euroopa linn: " + city[randomNumber]);

        }
    } 
} 
 