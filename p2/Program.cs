using System;
class Program
{
    static void Main()
    {
        string evenFile = "even.txt";
        string oddFile = "odd.txt";

        if (!File.Exists(evenFile)) File.Create(evenFile).Close();
        if (!File.Exists(oddFile)) File.Create(oddFile).Close();

        Random rnd = new Random();
        int evenCount = 0, oddCount = 0;

        using (StreamWriter evenWriter = new StreamWriter(evenFile, false))
        using (StreamWriter oddWriter = new StreamWriter(oddFile, false))
        {
            for (int i = 0; i < 10000; i++)
            {
                int num = rnd.Next(0, 100000); 

                if (num % 2 == 0)
                {
                    evenWriter.WriteLine(num);
                    evenCount++;
                }
                else
                {
                    oddWriter.WriteLine(num);
                    oddCount++;
                }
            }
        }

        Console.WriteLine($"Парних чисел: {evenCount}");
        Console.WriteLine($"Непарних чисел: {oddCount}");
    }
}
