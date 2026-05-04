using System;
using System.IO;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.Write("Введіть шлях до файлу: ");
        string path = Console.ReadLine();

        if (!File.Exists(path))
        {
            File.Create(path).Close();
            Console.WriteLine("Файл не існував");
        }

        string text = File.ReadAllText(path);

        int sentenceCount = text.Split(new[] { '.', '!', '?' }, StringSplitOptions.RemoveEmptyEntries).Length;
        int upperCount = text.Count(char.IsUpper);
        int lowerCount = text.Count(char.IsLower);

        string vowels = "аеєиіїоуюяАЕЄИІЇОУЮЯ";
        int vowelCount = text.Count(c => vowels.Contains(c));
        int consonantCount = text.Count(c => char.IsLetter(c) && !vowels.Contains(c));

        int wordCount = text.Split(new[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries).Length;

        Console.WriteLine($"Речень: {sentenceCount}");
        Console.WriteLine($"Великих літер: {upperCount}");
        Console.WriteLine($"Маленьких літер: {lowerCount}");
        Console.WriteLine($"Голосних: {vowelCount}");
        Console.WriteLine($"Приголосних: {consonantCount}");
        Console.WriteLine($"Слів: {wordCount}");
    }
}
