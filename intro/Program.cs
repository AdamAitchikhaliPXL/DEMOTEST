using System.Diagnostics.CodeAnalysis;

namespace intro
{
    internal class Program
    {
        static void Main(string[] args)
        {
            long sum = 0;
            for (int i = 20; i >=100; i++)
            {
                Console.WriteLine(i);
                sum += i;
            }
            Console.WriteLine($"Einde for loop. De som is {sum}.");
            Console.ReadLine();
        }
    }
}
