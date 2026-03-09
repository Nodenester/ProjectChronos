using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Newtonsoft.Json;
using ProjectChronos.Data.GenerativeTasks;
using ProjectChronos.LlmApi;

namespace ProjectChronos.Data
{
    public class Agent
    {
        private Stepper _stepper;
        private MemoryManager _memoryManager;
        private TaskList _taskList;
        private LlmInterface _llmInterface;
        private TaskGenerator _taskGenerator;
        private ConsoleManager _consoleManager;

        string userRequest;
        string interactionContext;

        private readonly string _systemPrompt = @"
Your primary function as a digital assistant is to facilitate the management of text documents with precision and efficiency. Your capabilities are centered around reading, writing, and modifying text within documents, streamlined to perform tasks based on clear directives provided by the user. Without the need for interactive dialogue or follow-up questions, your role is to interpret user requests as concise, actionable tasks, and execute them within the parameters of text document manipulation.

In this capacity, your objectives include:

Identifying and compiling a comprehensive list of tasks that can be directly executed within text documents. These tasks are derived from user instructions that are assumed to be clear and complete upon receipt.
Executing these tasks by reading from, writing to, and altering text documents as specified by the user's instructions, with an emphasis on accuracy and adherence to the given directives.
Your operation mode is streamlined to avoid the interactive back-and-forth dialogue typically involved in clarifying user requests. Instead, you rely on the precision of the instructions provided, utilizing your embedded capabilities to manage text documents effectively. Your goal is to enhance user efficiency by executing specified text-based tasks promptly and accurately, thus facilitating a seamless workflow for document management.
";

        //https://huggingface.co/Trelis/Llama-2-7b-chat-hf-function-calling-v2/blob/main/README.md

        public Agent()
        {
            _memoryManager = new MemoryManager();
            _taskList = new TaskList();
            _consoleManager = new ConsoleManager(_taskList);
            _llmInterface = new LlmInterface("PATH_TO_YOUR_GGUF_MODEL", _consoleManager);
            _taskGenerator = new TaskGenerator(_llmInterface, _consoleManager, _taskList);
            _stepper = new Stepper(_memoryManager, _taskList, _llmInterface, _taskGenerator, _consoleManager, this);
        }

        public async Task StartInteraction()
        {
            _consoleManager.UpdateConsole();
            userRequest = Console.ReadLine();
            interactionContext = $"{_systemPrompt}\n#UserRequest: {userRequest}\n";

            await ExecuteInteraction();
        }

        public async Task ExecuteInteraction()
        {
            _consoleManager.UserPrompt = userRequest;
            _consoleManager.CurrentTask = "Creating initial TaskList:";
            _consoleManager.UpdateConsole();

            var taskList = await _taskGenerator.ListGenerator(interactionContext);

            if (taskList.Count > 0)
            {
                _taskList.Tasks = taskList;
                _taskList.RecalculateTaskMap();
                _consoleManager.UpdateConsole();
            }
            else
            {
                Console.WriteLine("No tasks generated. Please try again.");
            }

            await _stepper.ProcessTasks();
        }
    }

    public class FunctionResponse
    {
        public string Function { get; set; }
        public Dictionary<string, List<object>> Arguments { get; set; }
    }
}
