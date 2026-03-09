using Newtonsoft.Json;
using ProjectChronos.Data;
using ProjectChronos.LlmApi;
using System;
using System.Threading.Tasks;
using System.Collections.Generic; // Make sure to include this for List

namespace ProjectChronos.Data.GenerativeTasks
{
    internal class EvaluateStep
    {
        private LlmInterface _llmInterface;
        private const int maxRetries = 10; // Define a maximum number of retries

        public EvaluateStep(LlmInterface llmInterface)
        {
            _llmInterface = llmInterface;
        }

        public async Task<string> Evaluate(TaskItem task)
        {
            string prompt = GenerateEvaluationPrompt(task.Description);
            var stopWords = new List<string> { "Execute", "Divide", "Impossible" };
            string llmResponse = "";
            int attempt = 0;

            do
            {
                llmResponse = await _llmInterface.ProcessTask(prompt, stopWords);
                var evaluationResult = InterpretLlmResponse(llmResponse);
                if (evaluationResult != "Unknown")
                {
                    task.IsReviewed = true;
                    return evaluationResult;
                }
                attempt++;
            } while (attempt < maxRetries);

            return "Unknown"; // After exhausting retries, decide on a default action or handling for "Unknown"
        }

        //change this to instead be more aware on how big the task is, 
        private string GenerateEvaluationPrompt(string taskDescription)
        {
            // Enhanced prompt that asks for a more nuanced evaluation of the task's complexity and size
            return $"Evaluate the task: '{taskDescription}'. Considering its scope, complexity, and the details provided, " +
                   $"is this task sufficiently large or complex that it requires division into smaller, more manageable substeps? " +
                   $"Please answer with 'No' if division is necessary, 'Yes' if it can be executed directly without further division, " +
                   $"or 'Impossible' if the task cannot be executed as described. Additionally, if division is recommended, " +
                   $"please suggest key areas or components that could logically define the substeps.";
        }


        private string InterpretLlmResponse(string response)
        {
            if (response.Contains("Yes", StringComparison.OrdinalIgnoreCase))
            {
                return "Execute";
            }
            else if (response.Contains("No", StringComparison.OrdinalIgnoreCase))
            {
                return "Divide";
            }
            else if (response.Contains("Impossible", StringComparison.OrdinalIgnoreCase))
            {
                return "Impossible";
            }
            else
            {
                return "Unknown";
            }
        }
    }
}
