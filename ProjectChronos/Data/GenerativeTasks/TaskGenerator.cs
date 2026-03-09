using Newtonsoft.Json;
using ProjectChronos.LlmApi;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ProjectChronos.Data.GenerativeTasks
{
    public class TaskGenerator
    {
        private LlmInterface _llmInterface;
        private ConsoleManager _consoleManager; 
        private TaskList _taskList;

        bool continueRequest = true;

        private const int MaxReloads = 3;
        private const int MaxRetries = 40;
        private int reloads = 0;
        private int retries = 0;

        public TaskGenerator(LlmInterface llmInterface, ConsoleManager consoleManager, TaskList taskList)
        {
            _llmInterface = llmInterface;
            _consoleManager = consoleManager;
            _taskList = taskList;
        }

        public async Task<List<TaskItem>> ListGenerator(string interactionContext)
        {
            var taskList = new List<TaskItem>();

            var functionMetadata = new Dictionary<string, object>
            {
                ["function"] = "TaskList",
                ["description"] = "The main goal divided into very many small executable tasks.",
                ["arguments"] = new List<Dictionary<string, string>>
            {
                new Dictionary<string, string>
                {
                    ["name"] = "tasks",
                    ["type"] = "array",
                    ["description"] = "All the small executable steps to reach the goal."
                }
            }
            };

            string functionMetadataJson = JsonConvert.SerializeObject(functionMetadata);
            string llmResponse = await LlmRequest(interactionContext, functionMetadataJson, false);

            continueRequest = true;
            retries = 0;
            reloads = 0;
            while (continueRequest)
            {
                bool failed = false;
                try
                {
                    FunctionResponse functionResponse = JsonConvert.DeserializeObject<FunctionResponse>(llmResponse);
                    if (functionResponse?.Arguments != null && functionResponse.Arguments.Count > 0)
                    {
                        foreach (var arg in functionResponse.Arguments)
                        {
                            foreach (var item in arg.Value)
                            {
                                if (arg.Value.Count() < 3)
                                {
                                    //Console.WriteLine("List too short, retrying.");
                                    llmResponse = await LlmRequest(interactionContext, functionMetadataJson, true);
                                    failed = true;
                                    break;
                                }
                                else
                                {
                                    string description = item.ToString().Replace("{", "").Replace("}", "").Trim();
                                    if (!TaskWithNameTypeAndDescriptionExists(description))
                                    {
                                        taskList.Add(new TaskItem(description));
                                    }
                                    if(taskList.Count > 0)
                                    {
                                        continueRequest = false;
                                    }
                                    else
                                    {
                                        taskList.Clear();
                                    }

                                    //string description = item.ToString().Replace("{", "").Replace("}", "").Trim();
                                    //taskList.Add(new TaskItem(description));
                                    //continueRequest = false;
                                }
                            }
                            if (failed) break;
                        }
                    }
                    else if (!failed)
                    {
                        //Console.WriteLine("JSON correct but unexpected, retrying.");
                        llmResponse = await LlmRequest(interactionContext, functionMetadataJson, true);
                        failed = true;
                    }
                }
                catch
                {
                    //Console.WriteLine("Failed to deserialize, retrying.");
                    llmResponse = await LlmRequest(interactionContext, functionMetadataJson, true);
                }
            }
            _consoleManager.CurrentTry = 0;
            _consoleManager.CurrentRestart = 0;
            _consoleManager.UpdateConsole();
            return taskList;
        }

        private async Task<string> LlmRequest(string context, string functionMetadata, bool isRetry = false)
        {
            string response = "";

            // Initial attempt
            if (!isRetry)
            {
                response = await _llmInterface.ProcessTaskWithFunctionCall(context, functionMetadata);
                return response;
            }
            else
            {
                _consoleManager.TotalRecalls++;
            }

            // Retry loop
            while (retries < MaxRetries)
            {
                //Console.WriteLine($"Retrying... Attempt {retries + 1} of {MaxRetries}");
                retries++;
                _consoleManager.CurrentTry = retries;
                response = await _llmInterface.ProcessTaskWithFunctionCall(context, functionMetadata, true);
                _consoleManager.UpdateConsole();
                return response;
            }

            if (retries >= MaxRetries && reloads < MaxReloads)
            {
                reloads++;
                retries = 0;
                _consoleManager.CurrentRestart = reloads;
                _consoleManager.CurrentTry = retries;
                //_consoleManager.UpdateConsole();
                await _llmInterface.ReloadModelAsync();
            }

            if (reloads >= MaxReloads)
            {
                continueRequest = false;
            }

            return response;
        }

        private bool TaskWithNameTypeAndDescriptionExists(string description)
        {
            var (nameValue, typeValue, hasValidDescription) = ExtractNameTypeAndCheckDescription(description);
            if (!hasValidDescription)
            {
                return false; // Early exit if description is invalid
            }

            foreach (var existingTask in _taskList.Tasks)
            {
                var (existingName, existingType, existingHasValidDescription) = ExtractNameTypeAndCheckDescription(existingTask.Description);
                if (existingHasValidDescription &&
                    nameValue.Equals(existingName, StringComparison.OrdinalIgnoreCase) &&
                    typeValue.Equals(existingType, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }

        private (string Name, string Type, bool HasValidDescription) ExtractNameTypeAndCheckDescription(string description)
        {
            var nameMatch = Regex.Match(description, "\"name\":\\s*\"([^\"]+)\"");
            var typeMatch = Regex.Match(description, "\"type\":\\s*\"([^\"]+)\"");
            var name = nameMatch.Success ? nameMatch.Groups[1].Value : string.Empty;
            var type = typeMatch.Success ? typeMatch.Groups[1].Value : string.Empty;
            bool hasValidDescription = !string.IsNullOrWhiteSpace(description); // Simple check, adjust based on actual structure
            return (name, type, hasValidDescription);
        }

    }
}
