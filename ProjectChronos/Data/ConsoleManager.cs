using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectChronos.Data
{
    public class ConsoleManager
    {
        private TaskList _taskList;
        public string UserPrompt = "";
        public string CurrentTask = "";
        public int CurrentTry = 0;
        public int CurrentRestart = 0;

        public int TokensGenerated = 0;
        public int TotalCalls = 0;
        public int TotalRecalls = 0;

        public ConsoleManager(TaskList taskList) 
        {
            _taskList = taskList;
            _taskList._consoleManager = this;
        }

        public void UpdateConsole()
        {
            Console.Clear();
            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine();
            }
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("         ____                  _              __     ______                                ");
            Console.WriteLine("        / __ \\ _____ ____     (_)___   _____ / /_   / ____/_____ ____   ____   ____   ____ ");
            Console.WriteLine("       / /_/ // ___// __ \\   / // _ \\ / ___// __/  / /    / ___// __ \\ / __ \\ / __ \\ / ___/");
            Console.WriteLine("      / ____// /   / /_/ /  / //  __// /__ / /_   / /___ / /   / /_/ // / / // /_/ /(__  ) ");
            Console.WriteLine("     /_/    /_/    \\____/__/ / \\___/ \\___/ \\__/   \\____//_/    \\____//_/ /_/ \\____//____/  ");
            Console.WriteLine("                        /___/                                                              ");
            Console.ForegroundColor = ConsoleColor.White;
            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine();
            }

            Console.WriteLine("What would you like the system to do?");

            if (UserPrompt.Length > 0)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine(UserPrompt);
                Console.ForegroundColor = ConsoleColor.White;

                Console.WriteLine();
            }

            if (CurrentTask.Length > 0)
            {
                string separator = new string('-', Console.WindowWidth);
                //Console.WriteLine($"{separator}");

                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.Cyan; // Choosing a color that stands out
                Console.WriteLine($"{separator}");
                Console.WriteLine("Metrics Summary");
                Console.WriteLine($"{separator}");
                Console.ForegroundColor = ConsoleColor.White; // Reset color for standard text

                // Structured layout for metrics
                // Notice the alignment of text for readability
                Console.WriteLine("Just the generated tokens, excluding inputs:");

                Console.ForegroundColor = ConsoleColor.Yellow; // Highlighting the metrics
                Console.Write("Tokens generated: ".PadRight(20)); // Ensure alignment
                Console.WriteLine(TokensGenerated);
                Console.Write("Total calls: ".PadRight(20)); // Alignment
                Console.WriteLine(TotalCalls);
                Console.Write("Total retries: ".PadRight(20)); // Alignment
                Console.WriteLine(TotalRecalls);

                Console.ForegroundColor = ConsoleColor.White; // Reset color after displaying metrics

                // End with a visual separator
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"{separator}");
                Console.ForegroundColor = ConsoleColor.White; // Reset to default color
                Console.WriteLine();

                Console.ForegroundColor = ConsoleColor.Gray;
                Console.WriteLine(CurrentTask);
                if (CurrentTry > 0)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Current try: " + CurrentTry + " Current Restart: " + CurrentRestart);
                    Console.ForegroundColor = ConsoleColor.White;
                }
                Console.WriteLine();
            }

            if (UserPrompt.Length > 0)
            {
                _taskList.PrintTasks();
            }
        }
    }
}
