using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ResumeJobProject.Models;
using ResumeJobProject.DTOs;

[Route("api/jobs")]
[ApiController]
public class JobsController : ControllerBase
{
    private readonly ResumeJobContext _context;

    public JobsController(ResumeJobContext context)
    {
        _context = context;
    }

    //(Student) Get a list of all jobs.
    [HttpGet]
    public async Task<IActionResult> GetAllJobs()
    {
        var jobs = await _context.Job
            .Select(j => new JobViewDto
            {
                JobId = j.JobId,
                HRId = j.HRId,
                JobTitle = j.JobTitle,
                CompanyName = j.CompanyName,
                JobDescription = j.JobDescription,
                Responsibilities = j.Responsibilities,
                ExperienceRequired = j.ExperienceRequired,
                SalaryRange = j.SalaryRange,
                EducationRequired = j.EducationRequired,
                JobType = j.JobType,
                WorkMode = j.WorkMode,
                MinimumATSScore = j.MinimumATSScore,
                CreatedAt = j.CreatedAt
            })
            .ToListAsync();

        return Ok(jobs);
    }

    // Get details of one specific job.
    [HttpGet("{jobId}")]
    public async Task<IActionResult> GetJobById(int jobId)
    {
        var job = await _context.Job.FindAsync(jobId);
        if (job == null) return NotFound();

        return Ok(new JobViewDto
        {
            JobId = job.JobId,
            HRId = job.HRId,
            JobTitle = job.JobTitle,
            CompanyName = job.CompanyName,
            JobDescription = job.JobDescription,
            Responsibilities = job.Responsibilities,
            ExperienceRequired = job.ExperienceRequired,
            SalaryRange = job.SalaryRange,
            EducationRequired = job.EducationRequired,
            JobType = job.JobType,
            WorkMode = job.WorkMode,
            MinimumATSScore = job.MinimumATSScore,
            CreatedAt = job.CreatedAt
        });
    }

    // (HR) Get only the jobs posted by this specific HR.
    [HttpGet("hr/{hrId}")]
    public async Task<IActionResult> GetJobsByHr(int hrId)
    {
        var jobs = await _context.Job
            .Where(j => j.HRId == hrId)
            .Select(j => new JobViewDto
            {
                JobId = j.JobId,
                HRId = j.HRId,
                JobTitle = j.JobTitle,
                CompanyName = j.CompanyName,
                JobDescription = j.JobDescription,
                Responsibilities = j.Responsibilities,
                ExperienceRequired = j.ExperienceRequired,
                SalaryRange = j.SalaryRange,
                EducationRequired = j.EducationRequired,
                JobType = j.JobType,
                WorkMode = j.WorkMode,
                MinimumATSScore = j.MinimumATSScore,
                CreatedAt = j.CreatedAt
            })
            .ToListAsync();

        return Ok(jobs);
    }

    // (HR) CREATE JOB
    [HttpPost]
    public async Task<IActionResult> CreateJob(JobPostDto dto)
    {
        var hrExists = await _context.HRProfile
            .AnyAsync(h => h.HrId == dto.HRId);

        if (!hrExists)
            return BadRequest("Invalid HR ID");

        var job = new Job
        {
            HRId = dto.HRId,
            JobTitle = dto.JobTitle,
            CompanyName = dto.CompanyName,
            JobDescription = dto.JobDescription,
            Responsibilities = dto.Responsibilities,
            ExperienceRequired = dto.ExperienceRequired,
            SalaryRange = dto.SalaryRange,
            EducationRequired = dto.EducationRequired,
            JobType = dto.JobType,
            WorkMode = dto.WorkMode,
            MinimumATSScore = dto.MinimumATSScore,
            CreatedAt = DateTime.Now
        };

        _context.Job.Add(job);
        await _context.SaveChangesAsync();

        return Ok("Job posted successfully");
    }

    //(HR) Edit job details
    [HttpPut("{jobId}")]
    public async Task<IActionResult> UpdateJob(int jobId, JobPostDto dto)
    {
        var job = await _context.Job.FindAsync(jobId);
        if (job == null) return NotFound();

        job.JobTitle = dto.JobTitle;
        job.CompanyName = dto.CompanyName;
        job.JobDescription = dto.JobDescription;
        job.Responsibilities = dto.Responsibilities;
        job.ExperienceRequired = dto.ExperienceRequired;
        job.SalaryRange = dto.SalaryRange;
        job.EducationRequired = dto.EducationRequired;
        job.JobType = dto.JobType;
        job.WorkMode = dto.WorkMode;
        job.MinimumATSScore = dto.MinimumATSScore;

        await _context.SaveChangesAsync();
        return Ok("Job updated successfully");
    }

    // (HR) DELETE JOB
    [HttpDelete("{jobId}")]
    public async Task<IActionResult> DeleteJob(int jobId)
    {
        var job = await _context.Job.FindAsync(jobId);
        if (job == null) return NotFound();

        _context.Job.Remove(job);
        await _context.SaveChangesAsync();
        return Ok("Job deleted successfully");
    }
}
