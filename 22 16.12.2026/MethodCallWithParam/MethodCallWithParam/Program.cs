namespace MethodCallWithParam
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Vali teema");
            Console.WriteLine("1. Nimi ja vanus");
            Console.WriteLine("2. Liitmine");
            //Intro meetod tuleb esile kutsuda

            string choice = Console.ReadLine();

            if (choice == "1")
            {
                Intro("Oskar", 16);
                Intro("Siim", 601);
            }
            else if (choice == "2")
            {
                Console.WriteLine("Sisesta kaks numbrit ja vajuta enter");
                int number1 = int.Parse(Console.ReadLine());
                int number2 = int.Parse(Console.ReadLine());

                int sum = pro.Adding(number1, number2);
            }
            else
            {
                Console.WriteLine("Mingi viga tuli proovi uuesti");
            }
            
            // kasutada if ja else, et kutsuda esile teine meetod; mis teeb liitmist
            // meetodi nimi on Adding

        }
        //Loome Intro meetodi, mis võtab vastu kaks muutujat (parameetrit)
        static void Intro(string name, int age)
        {
            Console.WriteLine($"Minu nimi on {name} ja ma olen {age} aastad vana");
        }

        public int Adding(int nr1, int nr2)
        {
            return nr1 + nr2;
        }
    }
}