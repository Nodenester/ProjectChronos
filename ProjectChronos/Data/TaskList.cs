using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ProjectChronos.Data
{
    public class TaskList
    {
        public List<TaskItem> Tasks = new List<TaskItem>();
        public Dictionary<int, TaskItem> _taskMap = new Dictionary<int, TaskItem>();
        private int _currentTaskIndex = 0;

        public ConsoleManager _consoleManager;

        public void AddTask(TaskItem task)
        {
            Tasks.Add(task);
            RecalculateTaskMap();
        }

        public TaskItem GotoTaskIndex(int index)
        {
            _currentTaskIndex = index;
            return _taskMap.TryGetValue(index, out TaskItem task) ? task : null;
        }

        public TaskItem GetTaskByIndex(int index)
        {
            return _taskMap.TryGetValue(index, out TaskItem task) ? task : null;
        }

        private bool _backtracked = false;
        public TaskItem GetNextTask()
        {
            var task = GetTaskByIndex(_currentTaskIndex);
            if (!_backtracked)
            {
                _currentTaskIndex++;
            }
            else
            {
                _backtracked = false;
            }
            _consoleManager.UpdateConsole();

            return task;
        }

        public bool GoToParentTaskAndCleanChildren()
        {
            if (_taskMap.TryGetValue(_currentTaskIndex, out TaskItem currentTask) && currentTask.ParentTaskIndex.HasValue)
            {
                _currentTaskIndex = currentTask.ParentTaskIndex.Value;
                if (_taskMap.TryGetValue(_currentTaskIndex, out TaskItem parentTask))
                {
                    parentTask.SubTasks.Clear();
                    RecalculateTaskMap();
                    _backtracked = true;
                    return true;
                }
            }
            else
            {
                ClearTaskListOnReset();
            }
            return false;
        }

        public void ClearTaskListOnReset()
        {
            Tasks.Clear();
            _taskMap.Clear();
            _currentTaskIndex = 0; 
            _backtracked = false;
            _consoleManager.UpdateConsole();
        }

        public TaskItem RemoveChildTasksAndReturn(int index)
        {
            _currentTaskIndex = index;
            if (_taskMap.TryGetValue(index, out TaskItem task))
            {
                task.SubTasks.Clear();
                RecalculateTaskMap();
                return task;
            }
            return null;
        }

        public void RecalculateTaskMap()
        {
            var tempMap = new Dictionary<int, TaskItem>();
            int index = 0;
            foreach (var task in Tasks)
            {
                MapTaskAndSubtasks(task, ref index, tempMap);
            }
            _taskMap = tempMap;
        }

        private void MapTaskAndSubtasks(TaskItem task, ref int index, Dictionary<int, TaskItem> tempMap, int? parentIndex = null)
        {
            tempMap[index] = task;
            task.ParentTaskIndex = parentIndex;
            int currentIndex = index;
            index++;
            foreach (var subTask in task.SubTasks)
            {
                MapTaskAndSubtasks(subTask, ref index, tempMap, currentIndex); 
            }
        }

        public void ResetTaskIndex()
        {
            _currentTaskIndex = 0;
        }

        public void PrintTasks()
        {
            int index = 0;
            foreach (var task in Tasks)
            {
                PrintTaskWithIndent(task, ref index, 0);
            }
        }

        private void PrintTaskWithIndent(TaskItem task, ref int index, int indentLevel)
        {
            task.Print(indentLevel, index == _currentTaskIndex - 1);

            index++;

            foreach (var subTask in task.SubTasks)
            {
                PrintTaskWithIndent(subTask, ref index, indentLevel + 1);
            }
        }

        public int TotalTasks => _taskMap.Count;
    }

    public class TaskItem
    {
        public string Description { get; set; }
        public List<TaskItem> SubTasks { get; set; }
        public bool IsComposite => SubTasks != null && SubTasks.Any();
        public int? ParentTaskIndex { get; set; }
        public bool IsReviewed { get; set; } = false;

        public TaskItem(string description, int? parentTaskIndex = null)
        {
            Description = description;
            SubTasks = new List<TaskItem>();
            ParentTaskIndex = parentTaskIndex;
        }

        public void AddSubTask(TaskItem subTask)
        {
            SubTasks.Add(subTask);
        }

        public void Print(int indentLevel, bool isCurrent)
        {
            string indent = new string(' ', indentLevel * 2); // Reduced indent size for compactness

            // Set color based on the review status, whether it's the current task, and task type
            if (isCurrent)
            {
                Console.ForegroundColor = ConsoleColor.Green; // Highlight the current task
            }
            else if (!IsReviewed)
            {
                Console.ForegroundColor = ConsoleColor.White; // Unreviewed tasks
            }
            else
            {
                Console.ForegroundColor = IsComposite ? ConsoleColor.Blue : ConsoleColor.Magenta; // Composite tasks in Blue, simple tasks in Magenta
            }

            // Preparing the visual separator for the current task
            string separator = new string('-', Console.WindowWidth - indent.Length);

            // Print the separator above the current task
            if (isCurrent)
            {
                Console.WriteLine($"{indent}{separator}");
            }

            string[] descriptionLines = Description.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);
            string printOut = $"{indent}- {descriptionLines[0]}";

            for (int i = 1; i < descriptionLines.Length; i++)
            {
                printOut += $"\n{indent}  {descriptionLines[i]}";
            }

            foreach (var subTask in SubTasks)
            {
                printOut += $" | {subTask.Description.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None)[0]}";
            }

            Console.WriteLine(printOut);

            // Print the separator below the current task
            if (isCurrent)
            {
                Console.WriteLine($"{indent}{separator}");
            }

            // Reset color to default after printing
            Console.ForegroundColor = ConsoleColor.White; // Adjust according to your console's default color scheme
        }
    }
}
