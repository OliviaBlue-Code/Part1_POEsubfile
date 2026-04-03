using System;
using System.Text.RegularExpressions;
using System.Threading;
using static System.Console;

namespace Part1_POE
{
    internal class GreetingandUserInteeraction
    {
        private string name;

        public GreetingandUserInteeraction(string name)
        {
            this.name = name;
        }

        public void DisplayGreeting()
        {
            int currentHour = DateTime.Now.Hour;
            string greeting = currentHour < 12 ? "Good Morning" : (currentHour < 17 ? "Good Afternoon" : "Good Evening");
            ForegroundColor = ConsoleColor.Yellow;
            TypeText($"\n{greeting}, {name}. I am Aegis, your Cybersecurity Assistant.");
            ResetColor();
        }

        public string GetName()
        {
            WriteLine("\n--- Security Verification ---");
            Thread thread = new Thread(() => TypeText("Please Enter Your Name: "));
            thread.Start();
            name = ReadLine();
            thread.Abort();

            while (true)
            {
                if (String.IsNullOrWhiteSpace(name))
                {
                    WriteLine("\nThis field cannot be empty. Please enter a name:");
                    thread = new Thread(() => TypeText("Please Enter Your Name: "));
                    thread.Start();
                    name = ReadLine();
                    thread.Abort();
                    continue;
                }
                if (name.Length < 4)
                {
                    WriteLine("Name must be at least 4 characters long:");
                    thread = new Thread(() => TypeText("Please Enter Your Name: "));
                    thread.Start();
                    name = ReadLine();
                    thread.Abort();
                    continue;
                }
                if (!Regex.IsMatch(name, @"^[a-zA-Z]+$"))
                {
                    WriteLine("Alphabets only, please. No numbers or symbols:");
                    thread = new Thread(() => TypeText("Please Enter Your Name: "));
                    thread.Start();
                    name = ReadLine();
                    thread.Abort();
                    continue;
                }
                break;
            }
            return name;
        }

        private void TypeText(string text)
        {
            foreach (char c in text)
            {
                Write(c);
                Thread.Sleep(50);
            }
        }
    }
}
