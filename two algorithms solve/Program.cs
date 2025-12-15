using System;

namespace SearchAlgorithms
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = { 2, 4, 6, 8, 10, 12, 14, 16 };
            int target = 10;

            Console.WriteLine("Linear Search:");
            int linearResult = LinearSearch(numbers, target);
            Console.WriteLine(linearResult != -1
                ? $"Number found at index {linearResult}"
                : "Number not found");

            Console.WriteLine("\nBinary Search:");
            int binaryResult = BinarySearch(numbers, target);
            Console.WriteLine(binaryResult != -1
                ? $"Number found at index {binaryResult}"
                : "Number not found");
        }

        static int LinearSearch(int[] array, int value)
        {
            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] == value)
                    return i;
            }
            return -1;
        }

        static int BinarySearch(int[] array, int value)
        {
            int left = 0;
            int right = array.Length - 1;

            while (left <= right)
            {
                int mid = (left + right) / 2;

                if (array[mid] == value)
                    return mid;
                else if (array[mid] < value)
                    left = mid + 1;
                else
                    right = mid - 1;
            }
            return -1;
        }
    }
}