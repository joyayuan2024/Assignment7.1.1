// You are a student who has recently taken an exam with your classmates.
// However, the professor has not yet provided the students with a sorted list of exam scores.
// To make things easier, you write a program to sort exam scores in ascending order
// using the selection sort algorithm. This way, you can obtain the sorted list of scores
// and see how you performed compared to your classmates. Also, you choose selection sort
// since that is an easy way of implementation.

using System;

class Program
{
    static void Main()
    {
        // Hardcoded exam scores
        double[] scores = { 89.5, 72.3, 95.8, 60.4, 83.0, 78.6, 91.2 };

        Console.WriteLine("Original Exam Scores:");
        PrintArray(scores);

        // Perform Selection Sort (ascending)
        SelectionSort(scores);

        Console.WriteLine("\nSorted Exam Scores (Ascending):");
        PrintArray(scores);
    }

    static void SelectionSort(double[] arr)
    {
        int n = arr.Length;

        for (int i = 0; i < n - 1; i++)
        {
            // Assume the smallest is at position i
            int minIndex = i;

            // Find the smallest element in the remaining unsorted part
            for (int j = i + 1; j < n; j++)
            {
                if (arr[j] < arr[minIndex])
                {
                    minIndex = j;
                }
            }

            // Swap if a smaller element was found
            if (minIndex != i)
            {
                double temp = arr[i];
                arr[i] = arr[minIndex];
                arr[minIndex] = temp;
            }
        }
    }

    static void PrintArray(double[] arr)
    {
        foreach (double score in arr)
        {
            Console.Write(score + " ");
        }
        Console.WriteLine();
    }
}

