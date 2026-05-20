using System;

namespace Lab1_6_Analysis
{
    public static class ArrayGenerator
    {
        public static int[] GenerateRandom(int size)
        {
            Random rand = new Random();
            int[] array = new int[size];

            for (int i = 0; i < size; i++)
            {
                array[i] = rand.Next(1, 1000000);
            }

            return array;
        }
    }
}