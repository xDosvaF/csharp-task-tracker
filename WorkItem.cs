namespace task_tracker
{
    public class WorkItem
    {
        private int WorkItemId { get; set; }
        private string? Description { get; set; }

        private enum StatusItem
        {
            todo,
            in_progress,
            done,
        }

        private StatusItem Status { get; set; }
        private DateTime CreatedAt { get; set; }
        private DateTime UpdateAt { get; set; }

        public WorkItem(int _WorkItemId, string _Description)
        {
            WorkItem = _WorkItemId;
            Description = _Description;
            Status = StatusItem.todo;
            CreatedAt = DateTime.Today;
            UpdateAt = DateTime.Today;
        }

        public void Update(string description)
        {
            Description = description;
            UpdateAt = DateTime.Today;
            Console.WriteLine("Update successfully!");
        }

        public void ChangeStatus(string newStatus)
        {
            switch (newStatus)
            {
                case "mark-in-progress":
                    Status = StatusItem.in_progress;
                    break;

                case "mark-done":
                    Status = StatusItem.done;
                    break;
            }
        }

        public void Show()
        {
            Console.WriteLine($"ID: {WorkItemId}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Status: {Status}");
            Console.WriteLine($"CreateAt: {CreatedAt}");
            Console.WriteLine($"UpdateAt: {UpdateAt}");
        }
    }
}
