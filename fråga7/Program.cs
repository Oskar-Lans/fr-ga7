using System;
namespace fråga7
{
    class Program
    {
        static void Main(string[] args)
        {
            int inmat;
            Console.WriteLine("Skriv ett negativt heltal för att avsluta");
            do
            {
                Console.WriteLine("Skriv ett positivt heltal");
                inmat = Int32.Parse(Console.ReadLine());
            } while (inmat >= 0);
        }
    }
}