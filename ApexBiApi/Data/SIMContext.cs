using ApexBiApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ApexBiApi.Data
{
    public class SIMContext : DbContext
    {
        public SIMContext(DbContextOptions<SIMContext> options) : base(options)
        {
        }
        public DbSet<SIMRecord> SIMRecords { get; set; }
        public DbSet<DataSet> DataSets { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<SIMRecord>()
                .HasIndex(s => s.DataSetId);
        }
    }
}
