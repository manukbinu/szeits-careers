using System.Text.Json;
using Anthropic;
using Anthropic.Models.Messages;
using Microsoft.Extensions.Options;
using Szeits.Application.Common.Interfaces;
using Szeits.Application.Common.Models;

namespace Szeits.Infrastructure.ResumeParsing;

/// <summary>Real AI-based resume parser. Extracts raw text the same way StubResumeParser does,
/// then sends it to Claude with a JSON schema (Structured Outputs) to populate the fields the
/// stub always left empty. Degrades to raw-text-only on any API failure so a resume upload is
/// never blocked by the AI call — see IResumeParser.</summary>
public class AnthropicResumeParser : IResumeParser
{
    private const int MaxResumeCharacters = 15_000;

    private readonly AnthropicClient _client;

    public AnthropicResumeParser(IOptions<AnthropicSettings> settings)
    {
        _client = new AnthropicClient { ApiKey = settings.Value.ApiKey };
    }

    public async Task<ResumeParseResult> ParseAsync(Stream fileContent, string fileName, string contentType, CancellationToken cancellationToken = default)
    {
        var rawText = ResumeTextExtractor.Extract(fileName, fileContent);
        if (string.IsNullOrWhiteSpace(rawText))
        {
            return new ResumeParseResult { RawText = rawText };
        }

        var truncated = rawText.Length > MaxResumeCharacters ? rawText[..MaxResumeCharacters] : rawText;

        try
        {
            var response = await _client.Messages.Create(new MessageCreateParams
            {
                Model = Model.ClaudeOpus4_8,
                MaxTokens = 4096,
                OutputConfig = new OutputConfig { Format = new JsonOutputFormat { Schema = ResumeSchema.Value } },
                Messages = [new() { Role = Role.User, Content = $"Extract structured fields from this resume text:\n\n{truncated}" }],
            }, cancellationToken: cancellationToken);

            var json = response.Content.Select(b => b.Value).OfType<TextBlock>().FirstOrDefault()?.Text;
            var parsed = json is not null ? JsonSerializer.Deserialize<ExtractedFields>(json, JsonOptions) : null;

            return parsed?.ToResumeParseResult(rawText) ?? new ResumeParseResult { RawText = rawText };
        }
        catch (Exception)
        {
            // API unreachable/rate-limited/unparseable — degrade to raw text only rather than
            // blocking the resume upload. Not a typed catch since the failure modes (network,
            // rate limit, deserialization) are all handled identically here.
            return new ResumeParseResult { RawText = rawText };
        }
    }

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private static class ResumeSchema
    {
        public static readonly Dictionary<string, JsonElement> Value = BuildSchema();

        private static Dictionary<string, JsonElement> BuildSchema()
        {
            const string schemaJson = """
            {
              "type": "object",
              "properties": {
                "fullName": { "type": ["string", "null"] },
                "email": { "type": ["string", "null"] },
                "mobileNumber": { "type": ["string", "null"] },
                "address": { "type": ["string", "null"] },
                "nationality": { "type": ["string", "null"] },
                "country": { "type": ["string", "null"] },
                "city": { "type": ["string", "null"] },
                "linkedInUrl": { "type": ["string", "null"] },
                "portfolioUrl": { "type": ["string", "null"] },
                "skills": { "type": "array", "items": { "type": "string" } },
                "education": {
                  "type": "array",
                  "items": {
                    "type": "object",
                    "properties": {
                      "institutionName": { "type": ["string", "null"] },
                      "degree": { "type": ["string", "null"] },
                      "fieldOfStudy": { "type": ["string", "null"] }
                    },
                    "required": ["institutionName", "degree", "fieldOfStudy"],
                    "additionalProperties": false
                  }
                },
                "certifications": {
                  "type": "array",
                  "items": {
                    "type": "object",
                    "properties": {
                      "name": { "type": ["string", "null"] },
                      "issuingOrganization": { "type": ["string", "null"] }
                    },
                    "required": ["name", "issuingOrganization"],
                    "additionalProperties": false
                  }
                },
                "experience": {
                  "type": "array",
                  "items": {
                    "type": "object",
                    "properties": {
                      "companyName": { "type": ["string", "null"] },
                      "jobTitle": { "type": ["string", "null"] },
                      "isCurrent": { "type": "boolean" }
                    },
                    "required": ["companyName", "jobTitle", "isCurrent"],
                    "additionalProperties": false
                  }
                },
                "totalYearsOfExperience": { "type": ["number", "null"] },
                "projects": {
                  "type": "array",
                  "items": {
                    "type": "object",
                    "properties": {
                      "projectName": { "type": ["string", "null"] },
                      "description": { "type": ["string", "null"] }
                    },
                    "required": ["projectName", "description"],
                    "additionalProperties": false
                  }
                },
                "languages": { "type": "array", "items": { "type": "string" } }
              },
              "required": [
                "fullName", "email", "mobileNumber", "address", "nationality", "country", "city",
                "linkedInUrl", "portfolioUrl", "skills", "education", "certifications", "experience",
                "totalYearsOfExperience", "projects", "languages"
              ],
              "additionalProperties": false
            }
            """;

            using var document = JsonDocument.Parse(schemaJson);
            return document.RootElement.EnumerateObject()
                .ToDictionary(p => p.Name, p => p.Value.Clone());
        }
    }

    private class ExtractedFields
    {
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? MobileNumber { get; set; }
        public string? Address { get; set; }
        public string? Nationality { get; set; }
        public string? Country { get; set; }
        public string? City { get; set; }
        public string? LinkedInUrl { get; set; }
        public string? PortfolioUrl { get; set; }
        public List<string> Skills { get; set; } = [];
        public List<ExtractedEducation> Education { get; set; } = [];
        public List<ExtractedCertification> Certifications { get; set; } = [];
        public List<ExtractedExperience> Experience { get; set; } = [];
        public decimal? TotalYearsOfExperience { get; set; }
        public List<ExtractedProject> Projects { get; set; } = [];
        public List<string> Languages { get; set; } = [];

        public ResumeParseResult ToResumeParseResult(string rawText) => new()
        {
            RawText = rawText,
            FullName = FullName,
            Email = Email,
            MobileNumber = MobileNumber,
            Address = Address,
            Nationality = Nationality,
            Country = Country,
            City = City,
            LinkedInUrl = LinkedInUrl,
            PortfolioUrl = PortfolioUrl,
            Skills = Skills,
            Education = Education.Select(e => new ParsedEducation
            {
                InstitutionName = e.InstitutionName,
                Degree = e.Degree,
                FieldOfStudy = e.FieldOfStudy,
            }).ToList(),
            Certifications = Certifications.Select(c => new ParsedCertification
            {
                Name = c.Name,
                IssuingOrganization = c.IssuingOrganization,
            }).ToList(),
            Experience = Experience.Select(e => new ParsedExperience
            {
                CompanyName = e.CompanyName,
                JobTitle = e.JobTitle,
                IsCurrent = e.IsCurrent,
            }).ToList(),
            TotalYearsOfExperience = TotalYearsOfExperience,
            Projects = Projects.Select(p => new ParsedProject
            {
                ProjectName = p.ProjectName,
                Description = p.Description,
            }).ToList(),
            Languages = Languages,
        };
    }

    private class ExtractedEducation
    {
        public string? InstitutionName { get; set; }
        public string? Degree { get; set; }
        public string? FieldOfStudy { get; set; }
    }

    private class ExtractedCertification
    {
        public string? Name { get; set; }
        public string? IssuingOrganization { get; set; }
    }

    private class ExtractedExperience
    {
        public string? CompanyName { get; set; }
        public string? JobTitle { get; set; }
        public bool IsCurrent { get; set; }
    }

    private class ExtractedProject
    {
        public string? ProjectName { get; set; }
        public string? Description { get; set; }
    }
}
