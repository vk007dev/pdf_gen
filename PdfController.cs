using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

[ApiController]
[Route("api/[controller]")]
public class PdfController : ControllerBase
{
    private readonly PdfService _pdfService;

    public PdfController(PdfService pdfService)
    {
        _pdfService = pdfService;
    }

    [HttpPost("generate")]
    public async Task<IActionResult> GeneratePdf([FromBody] PdfRequest request)
    {
        if (string.IsNullOrEmpty(request.HtmlContent))
        {
            return BadRequest("HTML content cannot be empty.");
        }

        try
        {
            var pdfBytes = await _pdfService.GeneratePdfFromHtmlAsync(request.HtmlContent, request.BaseUrl);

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
    public string? HtmlContent { get; set; }
    public string? BaseUrl { get; set; }
}
