using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ResumeJobProject.Models;
using ResumeJobProject.DTOs;
using ResumeJobProject.Services;

[Route("api/resumes")]
[ApiController]
public class ResumesController : ControllerBase
{
    private readonly ResumeJobContext _context;
    private readonly IWebHostEnvironment _env;
    private readonly IResumeTextExtractor _textExtractor;

    public ResumesController(
        ResumeJobContext context,
        IWebHostEnvironment env,
        IResumeTextExtractor textExtractor)
    {
        _context = context;
        _env = env;
        _textExtractor = textExtractor;
    }

    // ================================
    // UPLOAD RESUME (PDF)
    // ================================
    [HttpPost("upload")]
    public async Task<IActionResult> UploadResume([FromForm] ResumeUploadDto dto)
    {
        if (dto.File == null || dto.File.Length == 0)
            return BadRequest("No file uploaded");

        var studentExists = await _context.StudentProfile
            .AnyAsync(s => s.StudentId == dto.StudentId);

        if (!studentExists)
            return BadRequest("Invalid Student ID");

        var uploadsFolder = Path.Combine(_env.ContentRootPath, "Uploads", "Resumes");
        Directory.CreateDirectory(uploadsFolder);

        var fileName = $"{Guid.NewGuid()}_{dto.File.FileName}";
        var filePath = Path.Combine(uploadsFolder, fileName);

        // 1️⃣ Save PDF to disk
        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await dto.File.CopyToAsync(stream);
        }

        // 2️⃣ Extract text from PDF
        string extractedText;
        using (var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
        {
            extractedText = _textExtractor.ExtractTextFromPdf(stream);
        }

        // 3️⃣ Save resume data + extracted text
        var resume = new Resume
        {
            StudentId = dto.StudentId,
            ResumeName = dto.File.FileName,
            FilePath = filePath,
            ResumeText = extractedText, // ✅ IMPORTANT
            UploadedAt = DateTime.Now
        };

        _context.Resume.Add(resume);
        await _context.SaveChangesAsync();

        return Ok(new
        {
            Message = "Resume uploaded successfully",
            ResumeId = resume.ResumeId
        });
    }

    // ================================
    // GET RESUME BY ID (DOWNLOAD)
    // ================================
    [HttpGet("{resumeId}")]
    public async Task<IActionResult> GetResume(int resumeId)
    {
        var resume = await _context.Resume.FindAsync(resumeId);
        if (resume == null) return NotFound();

        var fileBytes = await System.IO.File.ReadAllBytesAsync(resume.FilePath);
        var fileName = Path.GetFileName(resume.FilePath);

        return File(fileBytes, "application/pdf", fileName);
    }

    // ================================
    // GET RESUMES BY STUDENT
    // ================================
    [HttpGet("student/{studentId}")]
    public async Task<IActionResult> GetResumesByStudent(int studentId)
    {
        var resumes = await _context.Resume
            .Where(r => r.StudentId == studentId)
            .Select(r => new ResumeReadDto
            {
                ResumeId = r.ResumeId,
                StudentId = r.StudentId,
                ResumeName = r.ResumeName,
                ResumeText = r.ResumeText,
                FilePath = r.FilePath,
                UploadedAt = r.UploadedAt
            })
            .ToListAsync();

        return Ok(resumes);
    }

    // ================================
    // DELETE RESUME
    // ================================
    [HttpDelete("{resumeId}")]
    public async Task<IActionResult> DeleteResume(int resumeId)
    {
        var resume = await _context.Resume.FindAsync(resumeId);
        if (resume == null) return NotFound();

        if (System.IO.File.Exists(resume.FilePath))
        {
            System.IO.File.Delete(resume.FilePath);
        }

        _context.Resume.Remove(resume);
        await _context.SaveChangesAsync();

        return Ok("Resume deleted successfully");
    }
}
