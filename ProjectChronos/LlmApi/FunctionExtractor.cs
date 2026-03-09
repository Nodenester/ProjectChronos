using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectChronos.LlmApi
{
    public class FunctionExtractor
    {
        public static List<string> ParseTaskList(string taskListData)
        {
            // Remove the /TaskList markers before splitting
            taskListData = taskListData.Replace("/TaskList", "").Trim();

            // Splitting the tasks by "."
            var tasksSplit = taskListData.Split(new[] { "." }, StringSplitOptions.RemoveEmptyEntries);
            var tasks = new List<string>();

            // Formatting each task correctly
            for (int i = 0; i < tasksSplit.Length; i++)
            {
                string trimmedTask = tasksSplit[i].Trim();
                if (!string.IsNullOrEmpty(trimmedTask))
                {
                    tasks.Add(trimmedTask);
                }
            }
            return tasks;
        }


        public static (string functionSymbol, string functionData) ExtractFunctionCallData(string text, List<string> symbols)
        {
            string latestSymbol = null;
            int latestPosition = -1;
            string functionData = null;

            // Iterate through each symbol to find the latest occurrence in the text
            foreach (var symbol in symbols)
            {
                int position = text.LastIndexOf(symbol);
                if (position > latestPosition)
                {
                    latestPosition = position;
                    latestSymbol = symbol;
                }
            }

            // If a symbol was found and it's not the end of the text, extract the data following it
            if (latestSymbol != null && latestPosition != -1)
            {
                int startIndexOfData = latestPosition + latestSymbol.Length;
                if (startIndexOfData < text.Length)
                {
                    functionData = text.Substring(startIndexOfData).Trim();
                    // Further process functionData to isolate it if needed
                }
            }

            return (latestSymbol, functionData);
        }
    }

}
