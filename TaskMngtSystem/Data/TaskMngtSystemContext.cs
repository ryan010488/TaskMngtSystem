using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TaskMngtSystem.Models;

namespace TaskMngtSystem.Data
{
    public class TaskMngtSystemContext : DbContext
    {
        public TaskMngtSystemContext (DbContextOptions<TaskMngtSystemContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Todo>()
                .Property(e => e.Id)
                .HasDefaultValueSql("NEWID()");

            modelBuilder.Entity<Todo>()
                .Property(e => e.CreatedDate)
                .HasDefaultValueSql("GETDATE()");

            modelBuilder.Entity<Todo>()
               .Property(o => o.Status)
               .HasConversion<int>();

            modelBuilder.Entity<Todo>()
               .Property(o => o.Priority)
               .HasConversion<int>();
        }

        public DbSet<TaskMngtSystem.Models.Todo> Todo { get; set; } = default!;
    }
}
