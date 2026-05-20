using System;
using System.Diagnostics;

namespace Lab1_6_Analysis
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            int N = 100;
            int[] sizes = { N, N * N, N * N * N };
            int iterations = 10;

            Console.WriteLine("=== Дослідження алгоритму сортування злиттям (Merge Sort) ===");
            Console.WriteLine($"Кількість ітерацій для усереднення: {iterations}\n");
            Console.WriteLine("Розмір (Кількість) \t Середній час (нс) \t Середній час (мс)");

            foreach (int size in sizes)
            {
                int[] originalArray = ArrayGenerator.GenerateRandom(size);
                double totalNanoseconds = 0;

                for (int i = 0; i < iterations; i++)
                {
                    int[] arrayToSort = (int[])originalArray.Clone();
                    int[] tempArray = new int[size];

                    Stopwatch stopwatch = Stopwatch.StartNew();

                    MergeSorter.Sort(arrayToSort, 0, arrayToSort.Length - 1, tempArray);

                    stopwatch.Stop();

                    double nanoseconds = stopwatch.ElapsedTicks * (1_000_000_000.0 / Stopwatch.Frequency);
                    totalNanoseconds += nanoseconds;
                }

                double averageNanoseconds = totalNanoseconds / iterations;
                double averageMilliseconds = averageNanoseconds / 1_000_000.0;

                Console.WriteLine($"{size,-18} \t {averageNanoseconds,-17:F0} \t {averageMilliseconds:F4}");
            }

            Console.WriteLine("\nНатисніть будь-яку клавішу для завершення...");
            Console.ReadKey();
        }
    }
}