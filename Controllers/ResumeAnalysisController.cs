using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ResumeJobProject.DTOs;
using ResumeJobProject.Models;
using ResumeJobProject.Services;

[Route("api/analysis")]
[ApiController]
public class AnalysisController : ControllerBase
{
    private readonly ResumeJobContext _context;
    private readonly IGeminiService _geminiService;
    public AnalysisController(ResumeJobContext context , IGeminiService geminiService)
    {
        _context = context;
        _geminiService = geminiService;
    }

    //TRIGGER ANALYSIS (SYSTEM)
    [HttpPost]
    public async Task<IActionResult> AnalyzeResume(AnalysisRequestDto dto)
    {
        var resume = await _context.Resume.FindAsync(dto.ResumeId);
        var job = await _context.Job.FindAsync(dto.JobId);

        if (resume == null || job == null)
            return BadRequest("Invalid ResumeId or JobId");

        var aiResult = await _geminiService.AnalyzeResumeAsync(
            resume.ResumeText,
            job.JobDescription
        );

        var analysis = new ResumeAnalysis
        {
            ResumeId = dto.ResumeId,
            JobId = dto.JobId,
            Score = aiResult.Score,
            Summary = aiResult.Summary,
            MissingKeywords = aiResult.MissingKeywords,
            Strengths = aiResult.Strengths,
            Weaknesses = aiResult.Weaknesses
        };

        _context.ResumeAnalysis.Add(analysis);
        await _context.SaveChangesAsync();

        return Ok(new AnalysisResultDto
        {
            ResumeId = analysis.ResumeId,
            JobId = analysis.JobId,
            Score = analysis.Score,
            Summary = analysis.Summary,
            MissingKeywords = analysis.MissingKeywords,
            Strengths = analysis.Strengths,
            Weaknesses = analysis.Weaknesses,
            CreatedAt = analysis.CreatedAt
        });

    }

    //GET ANALYSIS BY ID
    [HttpGet("{id}")]
    public async Task<IActionResult> GetAnalysisById(int id)
    {
        var analysis = await _context.ResumeAnalysis.FindAsync(id);
        if (analysis == null) return NotFound();

        return Ok(new AnalysisResultDto
        {
            ResumeId = analysis.ResumeId,
            JobId = analysis.JobId,
            Score = analysis.Score,
            Summary = analysis.Summary,
            MissingKeywords = analysis.MissingKeywords,
            Strengths = analysis.Strengths,
            Weaknesses = analysis.Weaknesses,
            CreatedAt = analysis.CreatedAt
        });
    }

    //Get analysis history for a specific resume.
    [HttpGet("resume/{resumeId}")]
    public async Task<IActionResult> GetAnalysisByResume(int resumeId)
    {
        var analyses = await _context.ResumeAnalysis
            .Where(a => a.ResumeId == resumeId)
            .Select(a => new AnalysisResultDto
            {
                ResumeId = a.ResumeId,
                JobId = a.JobId,
                Score = a.Score,
                Summary = a.Summary,
                MissingKeywords = a.MissingKeywords,
                Strengths = a.Strengths,
                Weaknesses = a.Weaknesses,
                CreatedAt = a.CreatedAt
            })
            .ToListAsync();

        return Ok(analyses);
    }
}
