using System;
using System.IO;

class Program
{
    static void Main()
    {
        double[] arr;

        Console.Write("Введіть кількість елементів масиву: ");
        int n = int.Parse(Console.ReadLine());
        arr = new double[n];

        for (int i = 0; i < n; i++)
        {
            Console.Write($"arr[{i}] = ");
            arr[i] = double.Parse(Console.ReadLine());
        }

        string fileName = "array.txt";

        using (StreamWriter sw = new StreamWriter(fileName, false))
        {
            foreach (double d in arr)
                sw.WriteLine(d);
        }

        Console.WriteLine("Масив збережено");

        if (!File.Exists(fileName))
        {
            File.Create(fileName).Close(); 
            Console.WriteLine("Файл не існував");
        }

        string[] lines = File.ReadAllLines(fileName);
        double[] loadedArr = new double[lines.Length];

        for (int i = 0; i < lines.Length; i++)
            loadedArr[i] = double.Parse(lines[i]);

        Console.WriteLine("Масив завантажено з файлу:");
        foreach (double d in loadedArr)
            Console.Write(d + " ");
    }
}
