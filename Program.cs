using System.Text.Json;

namespace task_tracker
{
    public class Program
    {
        public static string path = "./task.json";
        public static string json = File.ReadAllText(path);

        public static void Main(string[] args)
        {
            if (args.Length == 0)
            {
                Console.WriteLine("No written command");
                return;
            }

            switch (args[0])
            {
                case "add":
                {
                    if (args.Length < 2)
                    {
                        Console.WriteLine("Use: add <description>");
                        return;
                    }

                    int id = WorkItemStorage.ListWorkItem.Count();
                    WorkItemStorage.AddWorkItem(id, args[1]);
                    break;
                }
            }
            SerializeJsonFile();
        }

        public static void SerializeJsonFile()
        {
            string taskJson = JsonSerializer.Serialize(
                WorkItemStorage.ListWorkItem,
                new JsonSerializerOptions { WriteIndented = true }
            );
            File.WriteAllText(path, taskJson);
            Console.WriteLine(taskJson);
        }
    }
}
