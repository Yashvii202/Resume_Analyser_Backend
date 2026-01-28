using ResumeJobProject.Models.Gemini;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace ResumeJobProject.Services
{
    public class GeminiService : IGeminiService
    {
        private readonly HttpClient _http;
        private readonly IConfiguration _config;

        public GeminiService(HttpClient http, IConfiguration config)
        {
            _http = http;
            _config = config;
        }

        public async Task<GeminiAnalysisResult> AnalyzeResumeAsync(
            string resumeText,
            string jobDescription)
        {
            var apiKey = _config["Gemini:ApiKey"];

            var url =
  $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key={apiKey}";

            var prompt = $@"
You are an ATS (Applicant Tracking System) expert.

Analyze the resume against the job description.

Return ONLY in this format (no markdown, no extra text):

Score: <0-100>
Summary: <short summary>
Missing Keywords: <comma separated>
Strengths: <comma separated>
Weaknesses: <comma separated>

Resume:
{resumeText}

Job Description:
{jobDescription}
";

            var request = new
            {
                contents = new[]
                {
                    new
                    {
                        parts = new[]
                        {
                            new { text = prompt }
                        }
                    }
                }
            };

            var response = await _http.PostAsJsonAsync(url, request);
            var raw = await response.Content.ReadAsStringAsync();

            Console.WriteLine("Gemini Raw Response:");
            Console.WriteLine(raw);

            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException($"Gemini API Error: {raw}");
            }

            using var doc = JsonDocument.Parse(raw);

            var text =
                doc.RootElement
                   .GetProperty("candidates")[0]
                   .GetProperty("content")
                   .GetProperty("parts")[0]
                   .GetProperty("text")
                   .GetString();

            return ParseResponse(text);
        }

        private GeminiAnalysisResult ParseResponse(string? text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return new GeminiAnalysisResult();

            return new GeminiAnalysisResult
            {
                Score = ExtractInt(text, "Score"),
                Summary = ExtractText(text, "Summary"),
                MissingKeywords = ExtractText(text, "Missing Keywords"),
                Strengths = ExtractText(text, "Strengths"),
                Weaknesses = ExtractText(text, "Weaknesses")
            };
        }

        private int ExtractInt(string text, string key)
        {
            var match = Regex.Match(text, $@"{key}[:\s]+(\d+)", RegexOptions.IgnoreCase);
            return match.Success ? int.Parse(match.Groups[1].Value) : 0;
        }

        private string ExtractText(string text, string key)
        {
            var match = Regex.Match(text, $@"{key}[:\s]+(.+)", RegexOptions.IgnoreCase);
            return match.Success ? match.Groups[1].Value.Trim() : "None";
        }
    }
}
