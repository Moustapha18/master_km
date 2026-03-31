using Microsoft.EntityFrameworkCore;

namespace BlazorAppISIKM.Models
{
    public class BdMemoireContext : DbContext
    {
        protected readonly IConfiguration Configuration;
        public BdMemoireContext(IConfiguration configuration)
        {
            Configuration = configuration;
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            //  base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseNpgsql(Configuration.GetConnectionString("MemoireConnection"));

        }
        public DbSet<Memoire> Memoires { get; set; }

    }
}
