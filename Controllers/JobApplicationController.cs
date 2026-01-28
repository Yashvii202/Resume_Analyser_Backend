using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ResumeJobProject.DTOs;
using ResumeJobProject.Models;

[Route("api/applications")]
[ApiController]
public class JobApplicationsController : ControllerBase
{
    private readonly ResumeJobContext _context;

    public JobApplicationsController(ResumeJobContext context)
    {
        _context = context;
    }

    //(Student) Apply for a job (Only allowed if Score > Criteria).
    [HttpPost]
    public async Task<IActionResult> ApplyJob(
        int studentId,
        ApplyJobDto dto)
    {
        var job = await _context.Job.FindAsync(dto.JobId);
        if (job == null) return NotFound("Job not found");

        var analysis = await _context.ResumeAnalysis
            .Where(a => a.ResumeId == dto.ResumeId && a.JobId == dto.JobId)
            .OrderByDescending(a => a.CreatedAt)
            .FirstOrDefaultAsync();

        if (analysis == null)
            return BadRequest("Resume not analyzed for this job");

        if (analysis.Score < job.MinimumATSScore)
            return BadRequest("ATS score below job criteria");

        var alreadyApplied = await _context.JobApplication
            .AnyAsync(a =>
                a.JobId == dto.JobId &&
                a.StudentId == studentId);

        if (alreadyApplied)
            return BadRequest("Already applied to this job");

        var application = new JobApplication
        {
            JobId = dto.JobId,
            StudentId = studentId,
            ResumeId = dto.ResumeId,
            AnalysisId = analysis.AnalysisId,
            Status = "Applied"
        };

        _context.JobApplication.Add(application);
        await _context.SaveChangesAsync();

        return Ok("Job applied successfully");
    }

    //(Student) Get list of jobs I have applied to + Status.
    [HttpGet("student/my-jobs")]
    public async Task<IActionResult> MyApplications(int studentId)
    {
        var apps = await _context.JobApplication
            .Where(a => a.StudentId == studentId)
            .Select(a => new MyJobApplicationDto
            {
                ApplicationId = a.ApplicationId,
                JobId = a.JobId,
                JobTitle = a.Job.JobTitle,
                CompanyName = a.Job.CompanyName,
                Status = a.Status.ToString(),
                AppliedAt = a.AppliedAt
            })
            .ToListAsync();

        return Ok(apps);
    }

    //(HR) Get list of all applicants for a specific job ID.
    [HttpGet("job/{jobId}")]
    public async Task<IActionResult> ApplicantsForJob(int jobId)
    {
        var apps = await _context.JobApplication
            .Where(a => a.JobId == jobId)
            .Select(a => new JobApplicantDto
            {
                ApplicationId = a.ApplicationId,
                StudentId = a.StudentId,
                StudentName = a.StudentProfile.FullName,
                ResumeId = a.ResumeId,
                Score = a.ResumeAnalysis!.Score,
                Status = a.Status.ToString()
            })
            .ToListAsync();

        return Ok(apps);
    }

    //(HR) Update status (e.g., 'Applied' -> 'Shortlisted').
    [HttpPut("{appId}/status")]
    public async Task<IActionResult> UpdateStatus(
        int appId,
        UpdateApplicationStatusDto dto)
    {
        var app = await _context.JobApplication.FindAsync(appId);
        if (app == null) return NotFound();

        app.Status = dto.Status;
        await _context.SaveChangesAsync();

        return Ok("Application status updated");
    }

    //(Student) Withdraw application.
    [HttpDelete("{appId}")]
    public async Task<IActionResult> Withdraw(int appId)
    {
        var app = await _context.JobApplication.FindAsync(appId);
        if (app == null) return NotFound();

        app.Status = "Withdrawn";
        await _context.SaveChangesAsync();

        return Ok("Application withdrawn");
    }
}
