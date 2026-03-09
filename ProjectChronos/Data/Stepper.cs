using ProjectChronos.Data.GenerativeTasks;
using ProjectChronos.LlmApi;
using System;

namespace ProjectChronos.Data
{
    public class Stepper
    {
        private MemoryManager _memoryManager;
        private TaskList _taskList;
        private LlmInterface _llmInterface;
        private EvaluateStep _evaluateStep;
        private ExecuteTask _executeTask;
        private DevideStep _devideStep;
        private TaskGenerator _taskGenerator;
        private ConsoleManager _consoleManager;
        private Agent _agent;


        public Stepper(MemoryManager memoryManager, TaskList taskList, LlmInterface llmInterface, TaskGenerator taskGenerator, ConsoleManager consoleManager, Agent agent)
        {
            _memoryManager = memoryManager;
            _taskList = taskList;
            _llmInterface = llmInterface;
            _evaluateStep = new EvaluateStep(llmInterface);
            _executeTask = new ExecuteTask();
            _taskGenerator = taskGenerator;
            _devideStep = new DevideStep(taskList, taskGenerator);
            _consoleManager = consoleManager;
            _agent = agent;
        }

        public async Task ProcessTasks() 
        {
            _taskList.ResetTaskIndex();
            TaskItem currentTask = _taskList.GetNextTask();


            while (currentTask != null)
            {
                _consoleManager.CurrentTask = "Evaluating step:";
                string canExecuteDirectly = await _evaluateStep.Evaluate(currentTask);

                if (canExecuteDirectly == "Execute")
                {
                    _consoleManager.CurrentTask = "Executing step:";
                    _consoleManager.UpdateConsole();
                    await _executeTask.Execute(currentTask);
                }
                else if(canExecuteDirectly == "Divide")
                {
                    _consoleManager.CurrentTask = "Deviding step into substeps:";
                    _consoleManager.UpdateConsole();
                    await _devideStep.Devide(currentTask);
                }
                else if (canExecuteDirectly == "Impossible" || canExecuteDirectly == "Unknown") 
                {
                    _consoleManager.CurrentTask = "Resetting steps:";
                    _taskList.GoToParentTaskAndCleanChildren();
                    _consoleManager.UpdateConsole();
                }

                if (_taskList.Tasks.Count == 0)
                {
                    break;
                }
                currentTask = _taskList.GetNextTask();
            }

            if (_taskList.Tasks.Count == 0)
            {
                _consoleManager.UpdateConsole();
                await _agent.ExecuteInteraction();
            }
        }
    }
}
