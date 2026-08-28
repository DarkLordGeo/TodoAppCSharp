using Microsoft.EntityFrameworkCore;
using TodoApp.Model;
namespace TodoApp.Data
{
    public class TodoContext : DbContext
    {

        public TodoContext(DbContextOptions<TodoContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Todo>().HasData(
                new Todo
                {
                    Id = 1,
                    Title = "first",
                    isCompleted = false
                }
             );
        }

        public DbSet<Todo> Todos { get; set; }
    }
}
