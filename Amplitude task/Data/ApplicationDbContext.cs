using Amplitude_task.model;
using Microsoft.EntityFrameworkCore;

namespace Amplitude_task.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<studentMast> studentMast { get; set; }
        public DbSet<studentDet_> studentDet_ { get; set; }





    }

}
