using System;
using System.Collections.Generic;
using System.IO;
using System.Media;
using System.Threading;
using System.Text.RegularExpressions; // Required for Regex
using static System.Console;


namespace poePart1
{
    internal class Program
    {
        private string recordPath;
        private string name; // Make 'name' a private instance field

        static void Main(string[] args)
        {
            Program gv = new Program();

            //Play the Intro Voice
            gv.PlayVoice();

            // Show the ASCII Art
            gv.Ascii();

            // Get Name and greet based on time
            gv.GetName();

            // Start the Chat
            gv.Chat(gv.name); // Use the instance field 'name'
        }

        public Program()
        {
            // Setup the audio path
            string path_directory = AppDomain.CurrentDomain.BaseDirectory;
            // audio file 
            recordPath = Path.Combine(path_directory, "C:\\Users\\Student\\source\\repos\\Part1_POE\\PTT-20260315-WA0023 (online-audio-converter.com).wav");
            name = ""; // Initialize 'name'
        }

        public void PlayVoice()
        {
            try
            {
                using (SoundPlayer speechObj = new SoundPlayer(recordPath))
                {
                    speechObj.PlaySync();
                }
            }
            catch (Exception error)
            {
                WriteLine($"Error. Failed to play audio {error.Message}");
            }
        }

        public void Ascii()
        {
            ForegroundColor = ConsoleColor.Cyan;// color for ascii art
            WriteLine(@"


  |`-._/\_.-`|
  |    ||    |
  |___o()o___|
  |__((<>))__|
  \   o\/o   /
   \   ||   /
    \  ||  /
jgs  '.||.'
       ``
      _              _          __          _      
  /_\   ___  __ _(_)___   /\ \ \___   __| | ___ 
 //_\\ / _ \/ _` | / __| /  \/ / _ \ / _` |/ _ \
/  _  \  __/ (_| | \__ \/ /\  / (_) | (_| |  __/
\_/ \_/\___|\__, |_|___/\_\ \/ \___/ \__,_|\___|
            |___/                               ");


            ResetColor();// returns it to normal
        }
        public void GetName()// rules for name
        {
            WriteLine("\n--- Security Verification ---");
            WriteLine("Please Enter Your Name:");

            while (true)
            {
                if (String.IsNullOrWhiteSpace(name))
                {
                    WriteLine("This field cannot be empty. Please enter a name:");
                    name = ReadLine();
                    continue;
                }
                if (name.Length < 4)
                {
                    WriteLine("Name must be at least 4 characters long:");
                    name = ReadLine();
                    continue;
                }
                if (!Regex.IsMatch(name, @"^[a-zA-Z]+$"))
                {
                    WriteLine("Alphabets only, please. No numbers or symbols:");
                    name = ReadLine();
                    continue;
                }
                break;
            }

            int currentHour = DateTime.Now.Hour;//getting current time for user reply
            string greeting = currentHour < 12 ? "Good Morning" : (currentHour < 17 ? "Good Afternoon" : "Good Evening");

            ForegroundColor = ConsoleColor.Yellow;
            WriteLine($"\n{greeting}, {name}. I am Aegis, your Cybersecurity Assistant.");
            ResetColor();
        }

        public void Chat(string name)
        {
            string[] keywords = { "software", "web", "array", "oop", "debugging", "Phishing", "Ransomware", "Zero-Day Exploit", "Man-in-the-middle", "Social Engineering", "Brute Force Attack", "MFA", "Encryption", "Firewall", "IDS", "Zero Trust", "Sandboxing", "Vulnerability Assessment", "Penetration Testing", "SIEM", "Endpoint Security", "DLP", "Incident Response", "PoLP", "VPN" };
        
            string[] response = {
                "Software development is the process of designing, building, and maintaining applications.",
                "Web development focuses on websites using HTML, CSS, and JS.",
                "An array stores multiple values of the same type in one variable.",
                "OOP stands for Object-Oriented Programming (Classes, Objects, Inheritance).",
                "Debugging is identifying and fixing errors in your code.", " A type of malware that encrypts a victim's files. The attacker then demands a payment (ransom) to restore access.",
"An attack that targets a software vulnerability which is unknown to the software vendor. There are zero days of protection available for it",
"(MitM)is  attack where the perpetrator secretly relays and possibly alters the communication between two parties who believe they are directly communicating with each other.",
" The psychological manipulation of people into performing actions or divulging confidential information (e.g., Pretexting or Baiting).",
"A trial-and-error method used to guess login credentials or encryption keys by systematically trying every possible combination.",
"A Multi-Factor Authentication is a security system that requires more than one method of authentication from independent categories of credentials to verify the user's identity.",
"Is the  process of converting information or data into a code, especially to prevent unauthorized access.",
"Is a  network security device that monitors and filters incoming and outgoing network traffic based on an organization's previously established security policies.",
"An Intrusion Detection System is a device or software application that monitors a network or systems for malicious activity or policy violations.",
" Is a security framework requiring all users, whether in or outside the organizations network, to be authenticated and authorized before being granted access to applications and data.",
"Is a security mechanism for separating running programs, usually in an effort to mitigate system failures or software vulnerabilities from spreading.",
" Vulnerability Assessment is the process of identifying, quantifying, and prioritizing the vulnerabilities in a system.",
" SIEM or Security Information and Event Management is a software that provides real-time analysis of security alerts generated by applications and network hardware."

            };

            while (true)
            {
                WriteLine("------------------------------------------------------------------");
                WriteLine("\nAsk me about Software or Cybersecurity (Type 'exit' to quit):");

                ForegroundColor = ConsoleColor.Magenta;
                WriteLine($" {name}: ");

                string question = ReadLine().ToLower();
                ResetColor();

                if (question == "exit")
                {
                    WriteLine("Stay safe! Goodbye.");
                    break;
                }

                string[] splitted = question.Split(' ');
                bool found = false;

                foreach (string s in splitted)
                {
                    for (int i = 0; i < keywords.Length; i++)
                    {
                        if (s == keywords[i])
                        {
                            ForegroundColor = ConsoleColor.Cyan; // Chatbot Color
                            WriteLine($"Chatbot: {response[i]}");
                            ResetColor();
                            found = true;
                        }
                    }
                }

                if (!found)
                {
                    ForegroundColor = ConsoleColor.DarkGray;
                    WriteLine("Chatbot: Sorry, I don't recognize that topic. Please ask me about cybersecurity related topics like 'oop' or 'debugging'.");
                    ResetColor();
                }
            }

        }
        public void TypeText(string greeting)
        {
            foreach (char c in greeting)
            {
                Write(c);
                Thread.Sleep(500);
            }

           
        }

    }
}


