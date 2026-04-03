using System;
using System.Media;
using static System.Console;

namespace Part1_POE
{
    internal class Ascii
    {
        public void DisplayAsciiArt()
        {
            ForegroundColor = ConsoleColor.Cyan;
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

            ResetColor();
        }
    }
}

