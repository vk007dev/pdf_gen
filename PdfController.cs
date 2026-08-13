using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System.IO;
using HandlebarsDotNet;
using System.Text.Json;
using System.Collections.Generic;
using Microsoft.AspNetCore.Hosting;

[ApiController]
[Route("api/[controller]")]
public class PdfController : ControllerBase
{
    private readonly PdfService _pdfService;
    private readonly IWebHostEnvironment _env;

    public PdfController(PdfService pdfService, IWebHostEnvironment env)
    {
        _pdfService = pdfService;
        _env = env;
    }

    [HttpPost("generate")]
    public async Task<IActionResult> GeneratePdf([FromBody] PdfRequest request)
    {
        if (string.IsNullOrEmpty(request.TemplateName))
        {
            return BadRequest("TemplateName cannot be empty.");
        }

        // Prevent path traversal by ensuring the template name only contains valid characters
        // (alphanumeric, dashes, underscores) and no path separators.
        if (request.TemplateName.Contains('/') || request.TemplateName.Contains('\\') || request.TemplateName.Contains(".."))
        {
            return BadRequest("Invalid TemplateName.");
        }

        try
        {
            // Safely resolve the physical path for the template
            var templateDirectory = Path.Combine(_env.ContentRootPath, "Templates");
            var fullPath = Path.GetFullPath(Path.Combine(templateDirectory, $"{request.TemplateName}.html"));

            // Ensure the resolved path actually stays inside the Templates folder
            if (!fullPath.StartsWith(templateDirectory, System.StringComparison.OrdinalIgnoreCase))
            {
                 return BadRequest("Invalid Template Path.");
            }

            if (!System.IO.File.Exists(fullPath))
            {
                return NotFound($"Template not found: {request.TemplateName}");
            }

            // Read the template
            var templateContent = await System.IO.File.ReadAllTextAsync(fullPath);

            // Bind the dynamic data to the template
            var template = Handlebars.Compile(templateContent);
            var htmlContent = template(request.Data);

            // Generate the PDF
            var pdfBytes = await _pdfService.GeneratePdfFromHtmlAsync(htmlContent, request.BaseUrl);

            // Return File without filename so it sets Content-Disposition: inline (opens in browser)
            return File(pdfBytes, "application/pdf");
        }
        catch (System.Exception ex)
        {
            return StatusCode(500, $"Error generating PDF: {ex.Message}");
        }
    }
}

public class PdfRequest
{
    // E.g. "sample" (will map to Templates/sample.html)
    public string? TemplateName { get; set; }
    public Dictionary<string, object>? Data { get; set; }
    public string? BaseUrl { get; set; }
}
