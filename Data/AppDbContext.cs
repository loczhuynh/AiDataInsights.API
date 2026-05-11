using Microsoft.EntityFrameworkCore;
using AiDataInsights.API.Models;
using System.Collections.Generic;

namespace AiDataInsights.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<WorkloadRecord> WorkloadRecords => Set<WorkloadRecord>();
    }
}
