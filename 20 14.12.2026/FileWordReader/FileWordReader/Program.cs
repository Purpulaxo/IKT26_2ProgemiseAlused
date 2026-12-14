namespace FileWordReader
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Luuletus!");
            FileWordReader();
        }
        static void FileWordReader()
        {
            string line;
            int row = 1;
            
            try
            {
                using (StreamReader sr = new StreamReader("C:/Users/opilane/Desktop/luuletus.txt"))
                {
                    while (sr.EndOfStream == false)
                    {
                        line = sr.ReadLine();

                        //tahan, et iga rea ees oleks rea number
                        
                        
                        //tahan näha iga rea taga tähemärkide arvu
                        //mida peaks tegema, et hakkaks kuvama faili sisu konsoolis
                        Console.WriteLine(row + " " + line + " " + line.Length);
                        row++;
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Faili ei saa lugeda");
                Console.WriteLine(e.Message);
                throw;
            }

        }

    }

}
