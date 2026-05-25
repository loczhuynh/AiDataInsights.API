using AiDataInsights.API.Data;
using AiDataInsights.API.Models;
using Microsoft.EntityFrameworkCore;

namespace AiDataInsights.API.Services
{
    public class WorkloadService : IWorkloadService
    {
        private readonly AppDbContext _context;

        public WorkloadService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<WorkloadRecord>> GetAllAsync()
        {
            return await _context.WorkloadRecords
                .OrderByDescending(x => x.RecordDate)
                .ToListAsync();
        }

        public async Task<WorkloadRecord?> GetByIdAsync(int id)
        {
            return await _context.WorkloadRecords.FindAsync(id);
        }

        public async Task<WorkloadRecord> CreateAsync(WorkloadRecord record)
        {
            _context.WorkloadRecords.Add(record);
            await _context.SaveChangesAsync();
            return record;
        }
    }
}
