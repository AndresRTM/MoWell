using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MoWell.Models;

namespace MoWell.Data
{
    public class MoWellDBContext : IdentityDbContext<User>
    {
        public MoWellDBContext(DbContextOptions<MoWellDBContext> options) : base(options)
        {

        }        
      
        public DbSet<HealthLog> HealthLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<HealthLog>().HasIndex(usersLog => new { usersLog.UserId, usersLog.DateTime }).HasDatabaseName("HealthLog_UserId_DateTime");
        }


    }
}
