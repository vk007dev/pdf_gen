using PuppeteerSharp;
using PuppeteerSharp.Media;
using System.IO;
using System.Threading.Tasks;

public class PdfService
{
    public async Task<byte[]> GeneratePdfFromHtmlAsync(string htmlContent, string? baseUrl = null)
    {
        var fetcher = new BrowserFetcher();
        await fetcher.DownloadAsync();

        var launchOptions = new LaunchOptions
        {
            Headless = true,
            Args = new[] { "--no-sandbox", "--disable-setuid-sandbox" }
        };

        using var browser = await Puppeteer.LaunchAsync(launchOptions);
        using var page = await browser.NewPageAsync();

        // Inject a <base> tag to correctly resolve relative URLs for images/CSS
        if (!string.IsNullOrEmpty(baseUrl))
        {
            if (htmlContent.Contains("<head>", System.StringComparison.OrdinalIgnoreCase))
            {
                htmlContent = htmlContent.Replace("<head>", $"<head><base href=\"{baseUrl}\">", System.StringComparison.OrdinalIgnoreCase);
            }
            else
            {
                htmlContent = $"<head><base href=\"{baseUrl}\"></head>" + htmlContent;
            }
        }

        // Wait until all resources (images, fonts, styles) have finished loading
        var contentOptions = new SetContentOptions { WaitUntil = new[] { WaitUntilNavigation.Networkidle0 } };

        await page.SetContentAsync(htmlContent, contentOptions);

        var pdfOptions = new PdfOptions
        {
            Format = PaperFormat.A4,
            PrintBackground = true,
            MarginOptions = new MarginOptions
            {
                Top = "10mm",
                Bottom = "10mm",
                Left = "10mm",
                Right = "10mm"
            }
        };

        return await page.PdfDataAsync(pdfOptions);
    }
}
