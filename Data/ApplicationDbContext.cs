using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TaskTeamManagementPortal.Models;

namespace TaskTeamManagementPortal.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
    {
        public DbSet<TaskItem> TaskItems { get; set; }
    

        protected override void OnModelCreating(ModelBuilder builder)
            {
                base.OnModelCreating(builder);

                builder.Entity<TaskItem>().HasOne(task => task.CreatedBy).WithMany()
                        .HasForeignKey(task => task.CreatedById).OnDelete(DeleteBehavior.Restrict);

                builder.Entity<TaskItem>().HasOne(task => task.AssignedTo).WithMany()
                        .HasForeignKey(task => task.AssignedToId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}

