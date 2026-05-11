using AiDataInsights.API.Data;
using AiDataInsights.API.DTOs;
using AiDataInsights.API.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AiDataInsights.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WorkloadRecordsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public WorkloadRecordsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<WorkloadRecord>>> GetAll()
        {
            var records = await _context.WorkloadRecords
                .OrderByDescending(x => x.RecordDate)
                .ToListAsync();

            return Ok(records);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<WorkloadRecord>> GetById(int id)
        {
            var record = await _context.WorkloadRecords.FindAsync(id);

            if (record == null)
                return NotFound();

            return Ok(record);
        }

        [HttpPost]
        public async Task<ActionResult<WorkloadRecord>> Create(CreateWorkloadRecordDto dto)
        {
            var record = new WorkloadRecord
            {
                RecordDate = dto.RecordDate,
                Department = dto.Department,
                JobType = dto.JobType,
                Volume = dto.Volume,
                ProcessingTimeMinutes = dto.ProcessingTimeMinutes,
                ErrorCount = dto.ErrorCount,
                CreatedAt = DateTime.UtcNow
            };

            _context.WorkloadRecords.Add(record);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = record.Id }, record);
        }
    }
}
