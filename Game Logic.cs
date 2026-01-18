using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Game_Logic
    {
        public Game_Logic() { }
        public static List<Tuple<string, int>> leaderboard = new List<Tuple<string, int>>();
        public static void LoadGame(string userName)
        {
            Random random = new Random();
            int score = 0;
            for (int i = 0; i < 5; i++)
            {
                int operation = random.Next(0, 5);
                int a, b, correctAnswer = 0;
                string question = "";

                if (operation == 0)
                {
                    a = random.Next(0, 51);
                    b = random.Next(0, 51);
                    correctAnswer = a + b;
                    question = $"{a} + {b} = ?";
                }
                else if (operation == 1)
                {
                    a = random.Next(0, 51);
                    b = random.Next(0, a + 1);
                    correctAnswer = a - b;
                    question = $"{a} - {b} = ?";
                }
                else if (operation == 2)
                {
                    a = random.Next(0, 13);
                    b = random.Next(0, 13);
                    correctAnswer = a * b;
                    question = $"{a} * {b} = ?";
                }
                else
                {
                    b = random.Next(1, 11);
                    correctAnswer = random.Next(0, 11);
                    a = b * correctAnswer;
                    question = $"{a} / {b} = ?";
                }

                Console.WriteLine($"Question {i + 1}: {question}");
                Console.WriteLine("⏳ You have 5 seconds...");
                string userAnswer = Console.ReadLine();
                //bool answered = TryReadLine(5, out userAnswer);

                //if(!answered)
                //{
                //    Console.WriteLine("⏰ Time's up! Incorrect.\n");
                //    continue;
                //}

                if (Convert.ToInt32(userAnswer) == correctAnswer)
                {
                    Console.WriteLine("Correct!\n");
                    score++;
                }
                else
                {
                    Console.WriteLine("Incorrect!");
                }
            }
            Console.WriteLine($"Game Over {userName} your final score is {score}/5");
            leaderboard.Add(new Tuple<string, int>(userName, score));
            return;
        }

        public static string ShowLeaderBoard()
        {
            if (leaderboard.Count == 0) return "No Games Played";
            leaderboard.Sort((a,b)=> b.Item2.CompareTo(a.Item2));
            StringBuilder stringBuilder = new StringBuilder();
            foreach(var item in leaderboard)
            {
                stringBuilder.AppendLine($"Username : {item.Item1} Score :{item.Item2}");
            }
            return stringBuilder.ToString();
        }

        //public static bool TryReadLine(int timeoutSeconds, out string input)
        //{
        //    input = null;
        //    var task = Task.Run(() => Console.ReadLine());

        //    for (int i= timeoutSeconds;i>0;i--)
        //    {
        //        Console.Write($"\r⏳ Time left: {i} seconds ");
        //        Thread.Sleep(1000);

        //        if(task.IsCompleted)
        //        {
        //            input = task.Result;
        //            Console.WriteLine();
        //            return true;
        //        }
        //    }
        //    Console.WriteLine("\n⏰Times up!");
        //    return false;
        //}

    }
}
