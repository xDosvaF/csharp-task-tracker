namespace task_tracker
{
    public class WorkItemStorage
    {
        public static List<WorkItem> ListWorkItem { get; set; } = new List<WorkItem>();

        public static void List()
        {
            foreach (var item in ListWorkItem)
            {
                item.Show();
            }
        }

        public static void Update(int workItemId, string description)
        {
            var filterWorkItem = ListWorkItem.Where(p => p.WorkItemId == workItemId).Select(p => p);

            if (filterWorkItem.Count == 0)
            {
                Console.WriteLine("The task don't exists!");
                return;
            }

            foreach (var item in ListWorkItem)
            {
                item.Update = description;
            }
        }

        public static void ChangeStatus(int workItemId, string newStatus)
        {
            var filterWorkItem = ListWorkItem.Where(p => p.WorkItemId == workItemId).Select(p => p);

            if (filterWorkItem.Count == 0)
            {
                Console.WriteLine("The task don't exists!");
                return;
            }

            foreach (var item in ListWorkItem)
            {
                item.ChangeStatus = newStatus;
            }
        }
    }
}
