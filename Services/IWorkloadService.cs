using AiDataInsights.API.Models;

namespace AiDataInsights.API.Services
{
    public interface IWorkloadService
    {
        Task<IEnumerable<WorkloadRecord>> GetAllAsync();
        Task<WorkloadRecord?> GetByIdAsync(int id);
        Task<WorkloadRecord> CreateAsync(WorkloadRecord record);
    }
}
