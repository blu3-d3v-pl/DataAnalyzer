using System;
using System.Collections.Generic;
using System.Linq;

namespace DataAnalyzer
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Zaawansowany Analizator Danych v2.1 ===");
            List<double> dataset = new List<double>();
            
            while (true)
            {
                Console.WriteLine("\nMenu: 1) Generuj losowe 2) Wprowadź ręcznie 3) Analizuj 4) Wyczyść 5) Wyjście");
                Console.Write("Wybór: ");
                string opt = Console.ReadLine();

                if (opt == "5") break;

                switch (opt)
                {
                    case "1":
                        Console.Write("Ile liczb wygenerować? ");
                        if (int.TryParse(Console.ReadLine(), out int count))
                        {
                            Random rnd = new Random();
                            for (int i = 0; i < count; i++) dataset.Add(Math.Round(rnd.NextDouble() * 1000, 2));
                            Console.WriteLine($"Wygenerowano {count} elementów.");
                        }
                        break;
                    case "2":
                        Console.Write("Podaj liczby po przecinku: ");
                        string[] inputs = Console.ReadLine()?.Split(',');
                        if (inputs != null)
                        {
                            foreach (var val in inputs)
                            {
                                if (double.TryParse(val, out double num)) dataset.Add(num);
                            }
                        }
                        break;
                    case "3":
                        if (dataset.Count == 0) { Console.WriteLine("Brak danych!"); break; }
                        CalculateStatistics(dataset);
                        break;
                    case "4":
                        dataset.Clear();
                        Console.WriteLine("Pamięć wyczyszczona.");
                        break;
                    default:
                        Console.WriteLine("Zły wybór.");
                        break;
                }
            }
        }

        static void CalculateStatistics(List<double> data)
        {
            data.Sort();
            double sum = data.Sum();
            double mean = sum / data.Count;
            
            double median = 0;
            int count = data.Count;
            if (count % 2 == 0)
                median = (data[count / 2 - 1] + data[count / 2]) / 2.0;
            else
                median = data[count / 2];

            double sumOfSquaresOfDifferences = data.Select(val => (val - mean) * (val - mean)).Sum();
            double variance = sumOfSquaresOfDifferences / count;
            double stdDev = Math.Sqrt(variance);

            Console.WriteLine("\n--- Wyniki Analizy ---");
            Console.WriteLine($"Liczba elementów: {count}");
            Console.WriteLine($"Suma: {sum}");
            Console.WriteLine($"Średnia (Mean): {Math.Round(mean, 4)}");
            Console.WriteLine($"Mediana (Median): {median}");
            Console.WriteLine($"Wariancja: {Math.Round(variance, 4)}");
            Console.WriteLine($"Odchylenie standardowe: {Math.Round(stdDev, 4)}");
            Console.WriteLine($"Minimum: {data.First()}");
            Console.WriteLine($"Maksimum: {data.Last()}");
        }
    }
}
