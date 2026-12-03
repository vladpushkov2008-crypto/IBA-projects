using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text.Json;
using System.Xml.Linq;

class Program
{
    static void Main()
    {
        bool isFirstPlayerMove = true;
        string firstPlayerName;
        string secondPlayerName;
        while (true)
        {
            firstPlayerName = GetPlayerName();
            secondPlayerName = GetPlayerName();
            if(firstPlayerName == secondPlayerName)
            {
                Console.WriteLine("В игру должны играть два человека!");
                continue;
            }
            break;
        }

        string startWord = GetStartWord();
        List<string> words = new List<string>{ startWord };

        int timeLimit = 90000;
        Console.Clear();
        Console.WriteLine($"Игра началась! Начальное слово: {startWord.ToUpper()}. Каждый ход - 90 секунд!");

        while(true)
        {
            if (isFirstPlayerMove)
            {
                Console.WriteLine($"Составьте слово из букв первоначального (ход игрока 1: {firstPlayerName}): {startWord}");
            } else
            {
                Console.WriteLine($"Составьте слово из букв первоначального (ход игрока 2: {secondPlayerName}): {startWord}");
            }
            string? newword = ReadWordWithTimer(timeLimit, words, firstPlayerName, secondPlayerName);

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

            if(isFirstPlayerMove)
            {
                if(!GetPlayerPoint(firstPlayerName))
                {
                    Console.WriteLine("Имя не было найдено!");
                }
                isFirstPlayerMove = false;
            } else
            {
                if (!GetPlayerPoint(secondPlayerName))
                {
                    Console.WriteLine("Имя не было найдено!");
                }
                isFirstPlayerMove = true;
            }
        }

    }
    static string GetStartWord()
    {
        while(true)
        {
            Console.WriteLine("Вы можете использовать специальные команды во время игры: " +
                "'/show-words' - показывает использованные слова в этой игре; " +
                "'/score' – показывает общий счет по играм для текущих игроков" +
                "'/total-score' – показать общий счет для всех игроков");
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
    static string? ReadWordWithTimer(int timeLimit, List<string> words, string namePlayer1, string namePlayer2)
    {
        while(true)
        {
            var timer = new System.Timers.Timer();
            timer.Interval = timeLimit;
            timer.AutoReset = false;
            timer.Start();
            string input = (Console.ReadLine() ?? "").Trim().ToLower();

            if (!timer.Enabled || string.IsNullOrEmpty(input))
            {
                return null;
            }
            if (input == "/show-words")
            {
                foreach (string word in words)
                {
                    Console.WriteLine($"{word}");
                }
                Console.WriteLine($"Составьте слово из букв первоначального:");
                continue;
            }
            if (input == "/score")
            {
                List<Player>? players = new List<Player>();
                string jsonFromFile = File.ReadAllText("players.json");
                players = JsonSerializer.Deserialize<List<Player>>(jsonFromFile);
                Player? firstPlayer = players.FirstOrDefault(p => p.name == namePlayer1);
                Player? secondPlayer = players.FirstOrDefault(p => p.name == namePlayer2);
                Console.WriteLine($"Текщиуй счет для игрока 1: {firstPlayer.score}, для игрока 2: {secondPlayer.score}");
                Console.WriteLine($"Составьте слово из букв первоначального:");
                continue;
            }
            if(input == "/total-score")
            {
                List<Player>? players = new List<Player>();
                string jsonFromFile = File.ReadAllText("players.json");
                players = JsonSerializer.Deserialize<List<Player>>(jsonFromFile);
                foreach(Player player in players)
                {
                    Console.WriteLine($"Счет игрока {player.name}: {player.score}");
                }
                Console.WriteLine($"Составьте слово из букв первоначального:");
            }
            if (input != "/show-words" && input != "/score" && input != "/total-score")
            {
                timer.Stop();
                timer.Dispose();
                return input;
            }
        }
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

    static string GetPlayerName()
    {
        while (true)
        {
            Console.WriteLine("Введите свое имя: ");
            string? name = Console.ReadLine();
            if (name == null || name == "")
            {
                Console.WriteLine("Нельзя ввести пустую строку!");
                continue;
            }
            else
            {
                List<Player>? players = new List<Player>();
                if (File.Exists("players.json"))
                {
                    string jsonFromFile = File.ReadAllText("players.json");
                    if (!string.IsNullOrWhiteSpace(jsonFromFile))
                    {
                        players = JsonSerializer.Deserialize<List<Player>>(jsonFromFile);
                        bool isPlayerExist = players.Any(p => p.name == name);

                        if (isPlayerExist)
                        {
                            Console.WriteLine("Данное имя уже существует! ");
                            Console.WriteLine("Нажмите [Enter], чтобы продолжить под этим именем или [Escape], чтобы ввести другой ник.");
                            while (true)
                            {
                                ConsoleKey key = Console.ReadKey(true).Key;
                                if (key == ConsoleKey.Enter)
                                {
                                    return name;
                                }
                                if (key == ConsoleKey.Escape)
                                {
                                    break;
                                }
                            }
                        }
                        else
                        {
                            Player player = new Player(name, 0);
                            players.Add(player);
                            string jsonString = JsonSerializer.Serialize(players);
                            File.WriteAllText("players.json", jsonString);
                            return name;
                        }
                    } else
                    {
                        Player player = new Player(name, 0);
                        players.Add(player);
                        string jsonString = JsonSerializer.Serialize(players);
                        File.WriteAllText("players.json", jsonString);
                        return name;
                    }
                }
                else
                {
                    File.WriteAllText("players.json", []);
                    continue;
                }
                
            }
        }   
    }
    static bool GetPlayerPoint(string name)
    {
        List<Player>? players = new List<Player>();
        string jsonFromFile = File.ReadAllText("players.json");
        players = JsonSerializer.Deserialize<List<Player>>(jsonFromFile);
        Player? player = players.FirstOrDefault(p => p.name == name);
        if (player != null)
        {
            player.score += 1;
            File.WriteAllText("players.json", JsonSerializer.Serialize(players));
            return true;
        }else {
            return false;
        }
    }
    class Player
    {
        public string name { get; set; } = "";
        public int score { get; set; } = 0;
        public Player() { }
        public Player(string name, int score)
        {
            this.name = name;
            this.score = score;
        }
    }
}



