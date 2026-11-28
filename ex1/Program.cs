using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

class Program
{
    static void Main()
    {
        string startWord = GetStartWord();
        List<string> words = new List<string>{ startWord };

        int timeLimit = 100000;
        Console.Clear();
        Console.WriteLine($"Игра началась! Начальное слово: {startWord.ToUpper()}. Каждый ход - 15 секунд!");

        while(true)
        {
            Console.WriteLine($"Составьте слово из букв первоначального: {startWord}");
            string? newword = ReadWordWithTimer(timeLimit);

            if( newword == null )
            {
                Console.WriteLine($"\nВремя вышло! Вы проиграли!");
                break;
            }
            if(words.Contains(newword))
            {
                Console.WriteLine("Данное слово уже было использовано! Вы проиграли!");
                break;
            }if(!CanFormWord(newword, startWord))
            {
                Console.WriteLine("Слово нельзя составить из букв начального! Вы проиграли!");
                break;
            }
            words.Add(newword);
            Console.WriteLine("Принято!");
        }

    }
    static string GetStartWord()
    {
        while(true)
        {
            Console.WriteLine("Введите начальное слово (от 8 до 30 символов): ");
            string input =  (Console.ReadLine() ?? "").Trim().ToLower();

            if(input.Length >= 8 && input.Length <= 30)
            {
                return input;
            }
            Console.Clear();
            Console.WriteLine("Ошибка размерности слова!\n");
        }
    }
    static string? ReadWordWithTimer(int timeLimit)
    {
        var timer = new System.Timers.Timer();
        timer.Interval = timeLimit;
        timer.AutoReset = false;
        timer.Start();
        string input = (Console.ReadLine() ?? "").Trim().ToLower();

        if(!timer.Enabled || string.IsNullOrEmpty(input))
        {
            return null;
        }
        timer.Stop();
        timer.Dispose();
        return input;
    }
    static bool CanFormWord(string newword, string startWord)
    {
        if(newword == startWord)
        {
            return false;
        }
        List<char> letters = new List<char>(startWord);
        foreach(char letter in newword)
        {
            if(!(newword.Count( c => c == letter) == startWord.Count(c => c == letter))) {
                return false;
            }
        }
        return true;
    }
}



