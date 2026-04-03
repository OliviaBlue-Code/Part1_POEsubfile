using System;
using System.Threading;
using static System.Console;

namespace Part1_POE
{
    internal class UserResponses
    {
        public void Chat(string name)
        {
            string[] keywords = { "software", "web", "array", "oop", "debugging", "phishing", "ransomware", "zero-day-exploit", "man-in-the-middle", "social-engineering", "brute-force-attack", "mfa", "encryption", "firewall", "ids", "zero-trust", "sandboxing" };

            string[] response = { "Software development is the process of designing, building, and maintaining applications.",
                                  "Web development focuses on websites using HTML, CSS, and JS.", 
                                  "An array stores multiple values of the same type in one variable.",
                                  "OOP stands for Object-Oriented Programming (Classes, Objects, Inheritance).",
                                  "Debugging is identifying and fixing errors in your code.", 
                                  "Phishing is a cyber attack that uses disguised emails to trick victims into revealing sensitive information.", 
                                  "Ransomware is a type of malware that encrypts a victim's files. The attacker then demands a payment (ransom) to restore access.", 
                                  "Zero-Day-Exploit is an attack that targets a software vulnerability which is unknown to the software vendor. There are zero days of protection available for it", 
                                  "Man in the Middle or (MitM) is an attack where the perpetrator secretly relays and possibly alters the communication between two parties who believe they are directly communicating with each other.", 
                                  "Social Engineering is the psychological manipulation of people into performing actions or divulging confidential information (e.g., Pretexting or Baiting).", 
                                  "Brute Force Attack is a trial-and-error method used to guess login credentials or encryption keys by systematically trying every possible combination.", 
                                  "A Multi-Factor Authentication (MFA) is a security system that requires more than one method of authentication from independent categories of credentials to verify the user's identity.", 
                                  "Encryption is the process of converting information or data into a code, especially to prevent unauthorized access.", 
                                  "A Firewall is a network security device that monitors and filters incoming and outgoing network traffic based on an organization's previously established security policies.", 
                                  "An Intrusion Detection System (IDS) is a device or software application that monitors a network or systems for malicious activity or policy violations.", 
                                  "Zero Trust is a security framework requiring all users, whether in or outside the organizations network, to be authenticated and authorized before being granted access to applications and data.", 
                                  "Sandboxing is a security mechanism for separating running programs, usually in an effort to mitigate system failures or software vulnerabilities from spreading.", 
                                  };

            while (true)
            {
                WriteLine("------------------------------------------------------------------");
                WriteLine("\nAsk me about Software or Cybersecurity (Type 'exit' to quit):");
                ForegroundColor = ConsoleColor.Magenta;
                Write($"{name}: ");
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
                            ForegroundColor = ConsoleColor.Cyan;
                            TypeText($"Chatbot: {response[i]}\n");
                            ResetColor();
                            found = true;
                        }
                    }
                }

                if (!found)
                {
                    ForegroundColor = ConsoleColor.DarkGray;
                    TypeText("Chatbot: Sorry, I don't recognize that topic. Please ask me about cybersecurity related topics like 'oop' or 'debugging'.\n");
                    ResetColor();
                }
            }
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
