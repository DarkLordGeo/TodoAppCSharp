namespace TodoApp.Model
{
    public class Todo
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public bool isCompleted { get; set; }
    }
}

