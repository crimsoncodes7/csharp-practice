namespace SmallProblem;

class Program
{
    static void Main(string[] args)
    {
        string path = "tasks.txt";
        List<string> tasks = LoadTasks(path);

        Console.WriteLine("Current tasks:");
        PrintTasks(tasks);

        Console.WriteLine();
        Console.Write("New task: ");
        string newTask = Console.ReadLine();

        tasks.Add(newTask);
        SaveTasks(path, tasks);

        Console.WriteLine();
        Console.WriteLine("Updated tasks:");
        PrintTasks(tasks);

        Console.WriteLine();
        Console.Write("Task number to remove: ");
        int taskNumber = Convert.ToInt32(Console.ReadLine());

        bool removed = RemoveTask(tasks, taskNumber);
        Console.WriteLine(removed ? "Task removed" : "Invalid task number");
 
        SaveTasks(path, tasks);

        Console.WriteLine();
        Console.WriteLine("Final tasks:");
        PrintTasks(tasks);
    }

    static List<string> LoadTasks(string path)
    {
        List<string> tasks = new List<string>();

        if (!File.Exists(path))
        {
            return tasks;
        }

        string[] savedTasks = File.ReadAllLines(path);

        foreach (string task in savedTasks)
        {
            tasks.Add(task);
        }

        return tasks;
    }

    static void SaveTasks(string path, List<string> tasks)
    {
        File.WriteAllLines(path, tasks);
    }

    static bool RemoveTask(List<string> tasks, int taskNumber)
    {
        int index = taskNumber - 1;

        if (index < 0 || index >= tasks.Count)
        {
            return false;
        }

        tasks.RemoveAt(index);
        return true;
    }

    static void PrintTasks(List<string> tasks)
    {
        if (tasks.Count == 0)
        {
            Console.WriteLine("No tasks saved.");
            return;
        }
        
        for (int i = 0; i < tasks.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {tasks[i]}");
        }
    }
}