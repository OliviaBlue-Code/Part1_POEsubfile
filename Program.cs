using System;
using System.IO;
using System.Media;
using static System.Console;

namespace Part1_POE
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Ascii ascii = new Ascii();
            ascii.DisplayAsciiArt();

            AudioPlayer audio = new AudioPlayer();
            audio.PlayVoice();

            GreetingandUserInteeraction interaction = new GreetingandUserInteeraction("");
            string name = interaction.GetName();
            interaction.DisplayGreeting();

            UserResponses responses = new UserResponses();
            responses.Chat(name);
        }
    }

    public class AudioPlayer
    {
        private string recordPath;

        public AudioPlayer()
        {
            string path_directory = AppDomain.CurrentDomain.BaseDirectory;
            recordPath = Path.Combine(path_directory, "C:\\Users\\Student\\source\\repos\\Part1_POE\\PTT-20260315-WA0023 (online-audio-converter.com).wav");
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
                WriteLine($"Error.Failed to play audio {error.Message}");
            }
        }
    }
}