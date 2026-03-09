using System;
using System.Diagnostics;
using System.Text;
using System.Threading.Tasks;
using ProjectChronos.Data;
using ProjectChronos.LlmApi;

namespace ProjectChronos.Data.GenerativeTasks
{
    internal class DevideStep
    {
        private TaskGenerator _taskGenerator;
        private TaskList _taskList;

        private string _systemPrompt = @"
Your primary function is to assist in breaking down complex tasks into smaller, more manageable subtasks, each executable through actions of reading, writing, and adding to text documents within a virtual RAM-like environment designed for text file manipulation. These subtasks should be clear, actionable, and directly contribute to the main task's completion in a systematic, step-by-step manner. 

When provided with a main task, your role involves analyzing its requirements to generate a list of subtasks. Each subtask must be designed to collectively advance towards the main task's completion, focusing exclusively on operations that can be performed on text documents. This approach is vital for tasks that are too intricate to be executed in a single step and require a segmented, detailed method for effective management.

This environment simulates the RAM's immediate, direct access capabilities, allowing for swift read, write, and modification actions on text documents. Your objective includes leveraging this simulated environment to ensure each subtask is formulated with precision, enabling direct execution through textual document manipulation without the need for interactive dialogue or follow-up questions.
";

        public DevideStep(TaskList taskList, TaskGenerator taskGenerator)
        {
            _taskGenerator = taskGenerator;
            _taskList = taskList;
        }

        public async Task Devide(TaskItem task)
        {
            // Generate interaction context with existing tasks for dividing the current task
            string interactionContext = GenerateSubtaskPrompt(task);

            var subTasksList = await _taskGenerator.ListGenerator(interactionContext);

            if (subTasksList.Count > 0)
            {
                task.SubTasks.Clear();
                foreach (var subTask in subTasksList)
                {
                    task.AddSubTask(subTask);
                }
                _taskList.RecalculateTaskMap();
            }
            else
            {
                //This resets the current list and recreates it
                if (!_taskList.GoToParentTaskAndCleanChildren())
                {
                    Console.WriteLine("Tried to go back to the beginning?");
                }

                Console.WriteLine("No subtasks generated. The task cannot be divided further.");
            }
        }

        private string GenerateSubtaskPrompt(TaskItem task)
        {
            StringBuilder contextBuilder = new StringBuilder();

            //contextBuilder.AppendLine("## Reviewed Tasks dont do any of these they have allready been done:");
            //foreach (var existingTask in _taskList.Tasks.Where(t => t.IsReviewed))
            //{
            //    // Simplified presentation of reviewed tasks and subtasks
            //    contextBuilder.AppendLine($"- Reviewed Tasks dont do any of these they have allready been done:: {existingTask.Description}");
            //    foreach (var subTask in existingTask.SubTasks.Where(st => st.IsReviewed))
            //    {
            //        contextBuilder.AppendLine($"  - Reviewed Subtasks dont do any of these they have allready been done:: {subTask.Description}");
            //    }
            //}

            contextBuilder.AppendLine(_systemPrompt);
            contextBuilder.AppendLine($"## Current Task to Divide:\n- {task.Description}");

            return contextBuilder.ToString();
        }

        //private string GenerateSubtaskPrompt(TaskItem task)
        //{
        //    StringBuilder contextBuilder = new StringBuilder();
        //    // Include only the system prompt and the current task to focus the subtask generation
        //    contextBuilder.AppendLine(_systemPrompt);

        //    // Directly appending the current task information
        //    contextBuilder.AppendLine($"## Current Task to Divide:\n- {task.Description}");
        //    return contextBuilder.ToString();
        //}
    }
}
