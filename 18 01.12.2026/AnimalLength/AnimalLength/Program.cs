namespace AnimalLength
{
    internal class Program
    { 
        static void Main(string[] args)
        {
            
            string[] animal = {"koer", "kass", "jänes", "sipelgasiil", "lendorav" };

            int longername = animal[0].Length;
            string longernamestring = animal[0];

            for (int i = 0; i < animal.Length; i++)
            {
                if (longername < animal[i].Length) 
                {
                    longername = animal[i].Length;
                    longernamestring = animal[i];
                                    
                }
                int animallength = AnimalLength(animal[i]);
                Console.WriteLine(animal[i] + " = ");
                Console.WriteLine(animallength);
                Console.WriteLine();
            }
            Console.WriteLine("Pikim nimi oli {0} ja mille nime pikkkus oli: {1}", longernamestring, longername);
        }
        static int AnimalLength(string animal)
        {
            return animal.Length;
        }

    }
}

