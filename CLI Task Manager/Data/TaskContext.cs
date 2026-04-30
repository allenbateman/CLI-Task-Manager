using Microsoft.EntityFrameworkCore;

namespace CLI_Task_Manager.Data
{
    public class TaskContext : DbContext
    {
        // Define a DbSet for TaskItem entities
        public DbSet<TaskItem> Tasks { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Configure the database connection string (using SQLite for simplicity)
            optionsBuilder.UseSqlite("Data Source=tasks.db");
        }
    }
}
