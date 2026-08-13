using PuppeteerSharp;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
// Add controllers with NewtonsoftJson to correctly parse dynamic Dictionary<string, object> objects for Handlebars
builder.Services.AddControllers().AddNewtonsoftJson();
builder.Services.AddSingleton<PdfService>();

var app = builder.Build();

// Download the browser sequentially on startup to prevent concurrency issues/race conditions
var browserFetcher = new BrowserFetcher();
await browserFetcher.DownloadAsync();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
