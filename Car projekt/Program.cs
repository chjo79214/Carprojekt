using Microsoft.VisualBasic;
using System;
using System.Globalization;

namespace Car_projekt
{
    internal class Program
    {
        static void Main(string[] args)
        {
            String brand = "Toyota";
            String model = "Corolla";
            int year = 2020;
            Char gear = 'A';

            Console.WriteLine("brand: ");
            brand = Console.ReadLine();

            Console.WriteLine("model: ");
            model = Console.ReadLine();

            Console.WriteLine("year");
            year = int.Parse(Console.ReadLine());

            Console.WriteLine("gear");
            gear = char.Parse(Console.ReadLine());

            Console.WriteLine($"bilmærke:{brand}");
            Console.WriteLine($"bilmærke:{model}");
            Console.WriteLine($"bilmærke:{year}");
            Console.WriteLine($"bilmærke:{gear}");

            Console.WriteLine($"dit bilmærke er {brand} og det er moddellen {model}. Den kommer fra år {year} og den kører med {gear}");

          



        }
    }
}
