namespace task_tracker
{
    public class WorkItemStorage
    {
        string json = File.ReadAllText("./task.json");
        public static List<WorkItem> ListWorkItem { get; set; } = new List<WorkItem>();

        public static void List()
        {
            foreach (var item in ListWorkItem)
            {
                item.Show();
            }
        }

        public static void AddWorkItem(int workItemId, string description)
        {
            var newWorkItem = new WorkItem(workItemId, description);
            ListWorkItem.Add(newWorkItem);
            Console.WriteLine("New task created successfully!");
        }

        public static void Update(int workItemId, string description)
        {
            var filterWorkItem = ListWorkItem
                .Where(p => p.GetWorkItemId() == workItemId)
                .Select(p => p);

            if (filterWorkItem.Count() == 0)
            {
                Console.WriteLine("The task don't exists!");
                return;
            }

            foreach (var item in filterWorkItem)
            {
                foreach (var item_task in ListWorkItem)
                {
                    if (item_task.GetWorkItemId() == item.GetWorkItemId())
                        item_task.Update(description);
                }
            }
        }

        public static void ChangeStatus(int workItemId, string newStatus)
        {
            var filterWorkItem = ListWorkItem
                .Where(p => p.GetWorkItemId() == workItemId)
                .Select(p => p);

            if (filterWorkItem.Count() == 0)
            {
                Console.WriteLine("The task don't exists!");
                return;
            }

            foreach (var item in filterWorkItem)
            {
                foreach (var item_task in ListWorkItem)
                {
                    if (item_task.GetWorkItemId() == item.GetWorkItemId())
                        item_task.ChangeStatus(newStatus);
                }
            }
        }
    }
}
