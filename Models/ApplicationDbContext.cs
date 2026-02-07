using Microsoft.EntityFrameworkCore;

namespace TaskManagementApp.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<TaskItem> Tasks { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure TaskItem entity
            modelBuilder.Entity<TaskItem>(entity =>
            {
                entity.HasKey(e => e.TaskId);
                
                entity.Property(e => e.TaskTitle)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.Property(e => e.TaskDescription)
                    .IsRequired()
                    .HasMaxLength(1000);

                entity.Property(e => e.TaskStatus)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValue("Pending");

                entity.Property(e => e.Remarks)
                    .HasMaxLength(500);

                entity.Property(e => e.CreatedOn)
                    .IsRequired()
                    .HasDefaultValueSql("GETDATE()");

                entity.Property(e => e.LastUpdatedOn)
                    .IsRequired()
                    .HasDefaultValueSql("GETDATE()");

                entity.Property(e => e.CreatedByName)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.CreatedByUserId)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.LastUpdatedByName)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.LastUpdatedByUserId)
                    .IsRequired()
                    .HasMaxLength(50);

                // Create index on TaskDueDate for better search performance
                entity.HasIndex(e => e.TaskDueDate)
                    .HasDatabaseName("IX_Tasks_TaskDueDate");

                // Create index on TaskStatus for filtering
                entity.HasIndex(e => e.TaskStatus)
                    .HasDatabaseName("IX_Tasks_TaskStatus");

                // Create composite index for search functionality
                entity.HasIndex(e => new { e.TaskTitle, e.TaskStatus })
                    .HasDatabaseName("IX_Tasks_Title_Status");
            });

            // Seed initial data
            modelBuilder.Entity<TaskItem>().HasData(
                new TaskItem
                {
                    TaskId = 1,
                    TaskTitle = "Complete Project Documentation",
                    TaskDescription = "Write comprehensive documentation for the Task Management Application including setup instructions and user guide",
                    TaskDueDate = new DateTime(2026, 2, 14),
                    TaskStatus = "In Progress",
                    Remarks = "Focus on README.md and technical documentation",
                    CreatedOn = new DateTime(2026, 2, 7, 10, 0, 0),
                    LastUpdatedOn = new DateTime(2026, 2, 7, 10, 0, 0),
                    CreatedByName = "Admin User",
                    CreatedByUserId = "ADMIN001",
                    LastUpdatedByName = "Admin User",
                    LastUpdatedByUserId = "ADMIN001"
                },
                new TaskItem
                {
                    TaskId = 2,
                    TaskTitle = "Database Schema Design",
                    TaskDescription = "Design and implement the database schema with proper relationships and constraints",
                    TaskDueDate = new DateTime(2026, 2, 10),
                    TaskStatus = "Completed",
                    Remarks = "ER Diagram created and approved",
                    CreatedOn = new DateTime(2026, 2, 5, 9, 0, 0),
                    LastUpdatedOn = new DateTime(2026, 2, 7, 10, 0, 0),
                    CreatedByName = "Admin User",
                    CreatedByUserId = "ADMIN001",
                    LastUpdatedByName = "Admin User",
                    LastUpdatedByUserId = "ADMIN001"
                },
                new TaskItem
                {
                    TaskId = 3,
                    TaskTitle = "Implement Search Functionality",
                    TaskDescription = "Add search feature to filter tasks by title, status, and due date",
                    TaskDueDate = new DateTime(2026, 2, 12),
                    TaskStatus = "Pending",
                    Remarks = "Consider adding advanced filters",
                    CreatedOn = new DateTime(2026, 2, 7, 10, 0, 0),
                    LastUpdatedOn = new DateTime(2026, 2, 7, 10, 0, 0),
                    CreatedByName = "Developer",
                    CreatedByUserId = "DEV001",
                    LastUpdatedByName = "Developer",
                    LastUpdatedByUserId = "DEV001"
                }
            );
        }
    }
}
